using System.Security.Claims;
using EmployeeManagement.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace EmployeeManagement.Infrastructure.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        ArgumentNullException.ThrowIfNull(httpContextAccessor);

        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId => _httpContextAccessor.HttpContext?
        .User
        .FindFirst(ClaimTypes.NameIdentifier)?
        .Value;

    public string? UserName => _httpContextAccessor.HttpContext?
        .User
        .Identity?
        .Name;

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?
        .User
        .Identity?
        .IsAuthenticated == true;
}
