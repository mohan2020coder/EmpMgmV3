using Microsoft.Extensions.Primitives;

namespace EmployeeManagement.Web.Middleware;

public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-ID";

    private const int MaxLength = 128;

    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(
        RequestDelegate next,
        ILogger<CorrelationIdMiddleware> logger)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(logger);

        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = ResolveCorrelationId(context);

        context.TraceIdentifier = correlationId;
        context.Response.Headers[HeaderName] = correlationId;

        using var scope = _logger.BeginScope(
            new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId
            });

        await _next(context);
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        StringValues headerValue = context.Request.Headers[HeaderName];
        var candidate = headerValue.FirstOrDefault()?.Trim();

        if (!string.IsNullOrWhiteSpace(candidate) && IsValid(candidate))
        {
            return candidate;
        }

        return context.TraceIdentifier;
    }

    private static bool IsValid(string value)
    {
        return value.Length <= MaxLength && !value.Any(char.IsControl);
    }
}
