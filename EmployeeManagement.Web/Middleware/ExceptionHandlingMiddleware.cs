using EmployeeManagement.Core.Exceptions;

namespace EmployeeManagement.Web.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(environment);

        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Request {Method} {Path} was cancelled by the client.",
                context.Request.Method,
                context.Request.Path);
        }
        catch (AppException exception)
        {
            _logger.LogWarning(
                exception,
                "Application exception {ExceptionType} for {Method} {Path}.",
                exception.GetType().Name,
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                _logger.LogError(
                    exception,
                    "The response has already started and cannot be replaced.");
                throw;
            }

            var validationErrors = exception is ValidationException validationException
                ? validationException.Errors
                : null;

            await WriteProblemAsync(
                context,
                exception.StatusCode,
                "Request Error",
                exception.Message,
                validationErrors);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled exception for {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            if (_environment.IsDevelopment())
            {
                throw;
            }

            await WriteProblemAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Server Error",
                "An unexpected error occurred.",
                null);
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        IReadOnlyDictionary<string, string[]>? validationErrors)
    {
        var extensions = new Dictionary<string, object?>
        {
            ["traceId"] = context.TraceIdentifier
        };

        if (validationErrors is { Count: > 0 })
        {
            extensions["errors"] = validationErrors;
        }

        var result = Results.Problem(
            detail: detail,
            instance: context.Request.Path,
            statusCode: statusCode,
            title: title,
            extensions: extensions);

        await result.ExecuteAsync(context);
    }
}
