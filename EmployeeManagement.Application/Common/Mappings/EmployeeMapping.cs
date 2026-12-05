using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Application.Common.Mappings;

public static class EmployeeMapping
{
    public static string ToDisplayName(this Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        var parts = new[]
        {
            employee.FirstName,
            employee.MiddleName,
            employee.LastName
        }.Where(part => !string.IsNullOrWhiteSpace(part));

        return string.Join(" ", parts);
    }

    public static EmployeeDto ToDto(this Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        return new EmployeeDto(
            employee.Id,
            employee.EmployeeCode,
            employee.FirstName,
            employee.MiddleName,
            employee.LastName,
            employee.ToDisplayName(),
            employee.Email,
            employee.Phone,
            employee.DepartmentId,
            employee.Department?.Name ?? string.Empty,
            employee.DesignationId,
            employee.Designation?.Title ?? string.Empty,
            employee.ReportingManagerId,
            employee.ReportingManager?.ToDisplayName(),
            employee.JoiningDate,
            employee.EmploymentType,
            employee.EmploymentStatus);
    }
}
