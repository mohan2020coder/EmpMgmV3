namespace EmployeeManagement.Web.ViewModels;

public sealed class PhaseStatusViewModel
{
    public string Phase { get; init; } = string.Empty;

    public string EnvironmentName { get; init; } = string.Empty;

    public string DotNetVersion { get; init; } = string.Empty;

    public DateTime ServerTimeUtc { get; init; }

    public bool DatabaseConfigured { get; init; }

    public string DatabaseStatus { get; set; } = string.Empty;

    public string DatabaseMessage { get; set; } = string.Empty;
}
