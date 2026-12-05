namespace EmployeeManagement.Application.DTOs.Designations;

public sealed record DesignationDto(
    int Id,
    string Code,
    string Title,
    string? Description,
    int? ParentDesignationId,
    string? ParentDesignationTitle,
    short? Level,
    bool IsActive);
