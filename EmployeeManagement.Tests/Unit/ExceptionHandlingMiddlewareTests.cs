using EmployeeManagement.Core.Exceptions;
using EmployeeManagement.Web.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmployeeManagement.Tests.Unit;

public sealed class ExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_ConvertsAppExceptionToProblemDetails()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(
            _ => Task.FromException(new NotFoundException("Department", 42)),
            Environments.Production);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType);

        var body = await ReadBodyAsync(context);
        Assert.Contains("Department '42' was not found.", body);
        Assert.Contains("test-trace", body);
    }

    [Fact]
    public async Task InvokeAsync_IncludesValidationErrors()
    {
        var context = CreateContext();
        var errors = new Dictionary<string, string[]>
        {
            ["Name"] = new[] { "Name is required." }
        };
        var middleware = CreateMiddleware(
            _ => Task.FromException(new ValidationException(errors)),
            Environments.Production);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);

        var body = await ReadBodyAsync(context);
        Assert.Contains("Name is required.", body);
        Assert.Contains("errors", body);
    }

    [Fact]
    public async Task InvokeAsync_HidesUnexpectedExceptionDetailsInProduction()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(
            _ => Task.FromException(new InvalidOperationException("sensitive detail")),
            Environments.Production);

        await middleware.InvokeAsync(context);

        Assert.Equal(
            StatusCodes.Status500InternalServerError,
            context.Response.StatusCode);

        var body = await ReadBodyAsync(context);
        Assert.Contains("An unexpected error occurred.", body);
        Assert.DoesNotContain("sensitive detail", body);
        Assert.Contains("test-trace", body);
    }

    [Fact]
    public async Task CorrelationMiddleware_KeepsCorrelationIdOnProblemResponse()
    {
        var context = CreateContext();
        context.Request.Headers[CorrelationIdMiddleware.HeaderName] = "corr-error";

        var exceptionMiddleware = CreateMiddleware(
            _ => Task.FromException(new NotFoundException("Department", 42)),
            Environments.Production);
        var correlationMiddleware = new CorrelationIdMiddleware(
            exceptionMiddleware.InvokeAsync,
            NullLogger<CorrelationIdMiddleware>.Instance);

        await correlationMiddleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal(
            "corr-error",
            context.Response.Headers[CorrelationIdMiddleware.HeaderName].ToString());

        var body = await ReadBodyAsync(context);
        Assert.Contains("corr-error", body);
    }

    [Fact]
    public async Task InvokeAsync_RethrowsUnexpectedExceptionInDevelopment()
    {
        var context = CreateContext();
        var middleware = CreateMiddleware(
            _ => Task.FromException(new InvalidOperationException("developer detail")),
            Environments.Development);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => middleware.InvokeAsync(context));

        Assert.Equal("developer detail", exception.Message);
    }

    private static ExceptionHandlingMiddleware CreateMiddleware(
        RequestDelegate next,
        string environmentName)
    {
        return new ExceptionHandlingMiddleware(
            next,
            NullLogger<ExceptionHandlingMiddleware>.Instance,
            new TestHostEnvironment
            {
                EnvironmentName = environmentName
            });
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext
        {
            TraceIdentifier = "test-trace",
            RequestServices = new ServiceCollection()
                .AddLogging()
                .AddProblemDetails()
                .BuildServiceProvider()
        };

        context.Response.Body = new MemoryStream();

        return context;
    }

    private static async Task<string> ReadBodyAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;

        using var reader = new StreamReader(
            context.Response.Body,
            leaveOpen: true);

        return await reader.ReadToEndAsync();
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;

        public string ApplicationName { get; set; } = "EmployeeManagement.Tests";

        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

        public IFileProvider ContentRootFileProvider { get; set; } =
            new NullFileProvider();
    }
}
