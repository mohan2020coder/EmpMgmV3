using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EmployeeManagement.Tests.Integration;

public sealed class ApplicationSmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApplicationSmokeTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Database:CheckOnStartup", "false");
            builder.UseSetting("ConnectionStrings:DefaultConnection", string.Empty);
        });
    }

    [Fact]
    public async Task HomePage_ReturnsSuccessAndRendersStatusPage()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Employee Management System", content);
        Assert.Contains("Phase 4", content);
        Assert.Contains("Dashboard", content);
    }

    [Fact]
    public async Task HealthEndpoint_ReportsNotConfigured_WhenNoConnectionStringIsSet()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("not-configured", content);
    }
}
