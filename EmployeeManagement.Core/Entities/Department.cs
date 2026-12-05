using EmployeeManagement.Core.Common;

namespace EmployeeManagement.Core.Entities;

public sealed class Department : SoftDeletableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? HeadEmployeeId { get; set; }

    public Employee? HeadEmployee { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
