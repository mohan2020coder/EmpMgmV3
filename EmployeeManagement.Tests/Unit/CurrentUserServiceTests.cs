using System.Security.Claims;
using EmployeeManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Http;

namespace EmployeeManagement.Tests.Unit;

public sealed class CurrentUserServiceTests
{
    [Fact]
    public void Properties_ReturnAuthenticatedUserClaims()
    {
        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "42"),
                new Claim(ClaimTypes.Name, "Ada Lovelace")
            },
            authenticationType: "Test");

        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        var service = new CurrentUserService(accessor);

        Assert.True(service.IsAuthenticated);
        Assert.Equal("42", service.UserId);
        Assert.Equal("Ada Lovelace", service.UserName);
    }

    [Fact]
    public void Properties_ReturnEmptyValuesWithoutHttpContext()
    {
        var service = new CurrentUserService(new HttpContextAccessor());

        Assert.False(service.IsAuthenticated);
        Assert.Null(service.UserId);
        Assert.Null(service.UserName);
    }
}
