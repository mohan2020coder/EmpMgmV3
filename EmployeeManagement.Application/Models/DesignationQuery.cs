namespace EmployeeManagement.Application.Models;

public sealed class DesignationQuery : PagedQuery
{
    public string? Search { get; set; }

    public bool? IsActive { get; set; }
}
