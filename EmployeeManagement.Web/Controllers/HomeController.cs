using System.Diagnostics;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Web.Models;
using EmployeeManagement.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Web.Controllers;

public sealed class HomeController : Controller
{
    private readonly AppDbContext _dbContext;
    private readonly DatabaseOptions _databaseOptions;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        AppDbContext dbContext,
        DatabaseOptions databaseOptions,
        IWebHostEnvironment environment,
        ILogger<HomeController> logger)
    {
        _dbContext = dbContext;
        _databaseOptions = databaseOptions;
        _environment = environment;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new PhaseStatusViewModel
        {
            Phase = "Phase 1",
            EnvironmentName = _environment.EnvironmentName,
            DotNetVersion = Environment.Version.ToString(),
            ServerTimeUtc = DateTime.UtcNow,
            DatabaseConfigured = _databaseOptions.IsConfigured
        };

        if (!_databaseOptions.IsConfigured)
        {
            model.DatabaseStatus = "Not configured";
            model.DatabaseMessage =
                "Set ConnectionStrings:DefaultConnection with dotnet user-secrets. See docs/RUNNING_THE_APPLICATION.md.";
            return View(model);
        }

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(_databaseOptions.CheckTimeoutSeconds));

            var connected = await _dbContext.Database.CanConnectAsync(timeout.Token);

            model.DatabaseStatus = connected ? "Connected" : "Unavailable";
            model.DatabaseMessage = connected
                ? "PostgreSQL is reachable and the connection string is valid."
                : "PostgreSQL is reachable but the database could not be opened.";
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            model.DatabaseStatus = "Timed out";
            model.DatabaseMessage = "The database connectivity check timed out.";
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Database connectivity check failed.");

            model.DatabaseStatus = "Unavailable";
            model.DatabaseMessage = _environment.IsDevelopment()
                ? exception.Message
                : "The database could not be reached. See the application logs for details.";
        }

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
