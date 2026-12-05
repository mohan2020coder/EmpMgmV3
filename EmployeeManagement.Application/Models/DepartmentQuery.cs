namespace EmployeeManagement.Application.Models;

public sealed class DepartmentQuery : PagedQuery
{
    public string? Search { get; set; }

    public bool? IsActive { get; set; }
}
