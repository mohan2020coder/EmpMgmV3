using EmployeeManagement.Core.Interfaces;
using EmployeeManagement.Infrastructure.Data;
using EmployeeManagement.Infrastructure.Repositories;
using EmployeeManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Used only so the application can start before the development database
    /// password has been stored in user secrets. It contains no secret.
    /// </summary>
    private const string FallbackConnectionString =
        "Host=localhost;Port=5432;Database=employee_management_db;Username=emp_app;Timeout=3;Command Timeout=3";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var configuredConnectionString = configuration.GetConnectionString("DefaultConnection");
        var isConfigured = !string.IsNullOrWhiteSpace(configuredConnectionString);

        var effectiveConnectionString = FallbackConnectionString;
        if (isConfigured)
        {
            effectiveConnectionString = configuredConnectionString!;
        }

        var checkOnStartup = true;
        if (bool.TryParse(configuration["Database:CheckOnStartup"], out var parsedCheckOnStartup))
        {
            checkOnStartup = parsedCheckOnStartup;
        }

        var checkTimeoutSeconds = 3;
        if (int.TryParse(configuration["Database:CheckTimeoutSeconds"], out var parsedTimeout))
        {
            checkTimeoutSeconds = Math.Clamp(parsedTimeout, 1, 30);
        }

        services.AddSingleton(new DatabaseOptions
        {
            IsConfigured = isConfigured,
            CheckOnStartup = checkOnStartup,
            CheckTimeoutSeconds = checkTimeoutSeconds
        });

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(
                effectiveConnectionString,
                npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));

            options.UseSnakeCaseNamingConvention();
        });

        services.AddHttpContextAccessor();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

        return services;
    }
}
