using EmployeeManagement.Application.DTOs.Designations;
using EmployeeManagement.Core.Entities;

namespace EmployeeManagement.Application.Common.Mappings;

public static class DesignationMapping
{
    public static DesignationDto ToDto(this Designation designation)
    {
        ArgumentNullException.ThrowIfNull(designation);

        return new DesignationDto(
            designation.Id,
            designation.Code,
            designation.Title,
            designation.Description,
            designation.ParentDesignationId,
            designation.ParentDesignation?.Title,
            designation.Level,
            designation.IsActive);
    }
}
