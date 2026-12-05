using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Application.Common.Mappings;

public static class DepartmentMapping
{
    public static DepartmentDto ToDto(this Department department)
    {
        ArgumentNullException.ThrowIfNull(department);

        return new DepartmentDto(
            department.Id,
            department.Code,
            department.Name,
            department.Description,
            department.HeadEmployeeId,
            department.HeadEmployee?.ToDisplayName(),
            department.IsActive);
    }
}
