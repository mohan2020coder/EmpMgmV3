using EmployeeManagement.Web.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmployeeManagement.Tests.Unit;

public sealed class CorrelationIdMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_UsesIncomingCorrelationId()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[CorrelationIdMiddleware.HeaderName] = "corr-123";

        string? capturedTraceIdentifier = null;
        var middleware = new CorrelationIdMiddleware(
            requestContext =>
            {
                capturedTraceIdentifier = requestContext.TraceIdentifier;
                return Task.CompletedTask;
            },
            NullLogger<CorrelationIdMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal("corr-123", capturedTraceIdentifier);
        Assert.Equal("corr-123", context.TraceIdentifier);
        Assert.Equal(
            "corr-123",
            context.Response.Headers[CorrelationIdMiddleware.HeaderName].ToString());
    }

    [Fact]
    public async Task InvokeAsync_FallsBackToTraceIdentifierForInvalidHeader()
    {
        var context = new DefaultHttpContext
        {
            TraceIdentifier = "fallback-trace"
        };
        context.Request.Headers[CorrelationIdMiddleware.HeaderName] = new string('a', 129);

        string? capturedTraceIdentifier = null;
        var middleware = new CorrelationIdMiddleware(
            requestContext =>
            {
                capturedTraceIdentifier = requestContext.TraceIdentifier;
                return Task.CompletedTask;
            },
            NullLogger<CorrelationIdMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal("fallback-trace", capturedTraceIdentifier);
        Assert.Equal("fallback-trace", context.TraceIdentifier);
        Assert.Equal(
            "fallback-trace",
            context.Response.Headers[CorrelationIdMiddleware.HeaderName].ToString());
    }
}
