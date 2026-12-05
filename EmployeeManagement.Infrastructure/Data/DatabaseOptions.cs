namespace EmployeeManagement.Infrastructure.Data;

/// <summary>
/// Describes whether the PostgreSQL connection string has been configured and
/// how the startup connectivity check should behave.
/// </summary>
public sealed class DatabaseOptions
{
    public bool IsConfigured { get; init; }

    public bool CheckOnStartup { get; init; } = true;

    public int CheckTimeoutSeconds { get; init; } = 3;
}
