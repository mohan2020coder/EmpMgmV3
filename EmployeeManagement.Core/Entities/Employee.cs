using EmployeeManagement.Core.Common;
using EmployeeManagement.Core.Enums;

namespace EmployeeManagement.Core.Entities;

public sealed class Employee : SoftDeletableEntity
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public string LastName { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? AlternatePhone { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? PostalCode { get; set; }

    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public int DesignationId { get; set; }

    public Designation Designation { get; set; } = null!;

    public int? ReportingManagerId { get; set; }

    public Employee? ReportingManager { get; set; }

    public DateOnly JoiningDate { get; set; }

    public EmploymentType EmploymentType { get; set; }

    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Active;

    public decimal Salary { get; set; }

    public ICollection<Employee> DirectReports { get; set; } = new List<Employee>();
}
