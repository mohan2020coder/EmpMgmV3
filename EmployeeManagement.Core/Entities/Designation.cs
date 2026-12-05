using EmployeeManagement.Core.Common;

namespace EmployeeManagement.Core.Entities;

public sealed class Designation : SoftDeletableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? ParentDesignationId { get; set; }

    public Designation? ParentDesignation { get; set; }

    public short? Level { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Designation> ChildDesignations { get; set; } = new List<Designation>();

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
