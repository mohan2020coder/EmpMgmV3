using EmployeeManagement.Application;
using EmployeeManagement.Infrastructure;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Web.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllersWithViews();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapGet("/health", async (
    AppDbContext dbContext,
    DatabaseOptions databaseOptions,
    CancellationToken cancellationToken) =>
{
    if (!databaseOptions.IsConfigured)
    {
        return Results.Json(new
        {
            status = "ok",
            database = "not-configured",
            message = "ConnectionStrings:DefaultConnection is not configured."
        });
    }

    try
    {
        var connected = await dbContext.Database.CanConnectAsync(cancellationToken);

        return Results.Json(
            new
            {
                status = connected ? "ok" : "degraded",
                database = connected ? "connected" : "unavailable"
            },
            statusCode: connected
                ? StatusCodes.Status200OK
                : StatusCodes.Status503ServiceUnavailable);
    }
    catch (Exception)
    {
        return Results.Json(
            new
            {
                status = "degraded",
                database = "unavailable"
            },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

var databaseOptions = app.Services.GetRequiredService<DatabaseOptions>();
if (databaseOptions.CheckOnStartup)
{
    await CheckDatabaseOnStartupAsync(app, databaseOptions);
}

app.Run();

static async Task CheckDatabaseOnStartupAsync(WebApplication app, DatabaseOptions options)
{
    await using var scope = app.Services.CreateAsyncScope();

    var logger = scope.ServiceProvider
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("Startup.Database");

    if (!options.IsConfigured)
    {
        logger.LogWarning(
            "PostgreSQL connection string is not configured. Set ConnectionStrings:DefaultConnection with dotnet user-secrets.");
        return;
    }

    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    try
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(options.CheckTimeoutSeconds));
        var connected = await dbContext.Database.CanConnectAsync(timeout.Token);

        if (connected)
        {
            logger.LogInformation("PostgreSQL connection verified.");
        }
        else
        {
            logger.LogWarning("PostgreSQL is reachable but the database could not be opened.");
        }
    }
    catch (Exception exception)
    {
        logger.LogWarning(exception, "PostgreSQL connectivity check failed. The application will still start.");
    }
}

public partial class Program
{
}
