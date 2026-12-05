using EmployeeManagement.Core.Enums;

namespace EmployeeManagement.Application.DTOs.Employees;

public sealed record EmployeeDto(
    int Id,
    string EmployeeCode,
    string FirstName,
    string? MiddleName,
    string LastName,
    string FullName,
    string Email,
    string Phone,
    int DepartmentId,
    string DepartmentName,
    int DesignationId,
    string DesignationTitle,
    int? ReportingManagerId,
    string? ReportingManagerName,
    DateOnly JoiningDate,
    EmploymentType EmploymentType,
    EmploymentStatus EmploymentStatus);
