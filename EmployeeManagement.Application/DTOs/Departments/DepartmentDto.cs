namespace EmployeeManagement.Application.DTOs.Departments;

public sealed record DepartmentDto(
    int Id,
    string Code,
    string Name,
    string? Description,
    int? HeadEmployeeId,
    string? HeadEmployeeName,
    bool IsActive);
