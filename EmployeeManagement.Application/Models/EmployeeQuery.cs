using EmployeeManagement.Core.Enums;

namespace EmployeeManagement.Application.Models;

public sealed class EmployeeQuery : PagedQuery
{
    public string? Search { get; set; }

    public int? DepartmentId { get; set; }

    public int? DesignationId { get; set; }

    public EmploymentStatus? EmploymentStatus { get; set; }
}
