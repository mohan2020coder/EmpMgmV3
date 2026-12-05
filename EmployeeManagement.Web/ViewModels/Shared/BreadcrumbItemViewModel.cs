namespace EmployeeManagement.Web.ViewModels.Shared;

public sealed record BreadcrumbItemViewModel(string Label, string? Url = null, bool IsActive = false);
