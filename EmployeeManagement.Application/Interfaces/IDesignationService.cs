using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Designations;
using EmployeeManagement.Application.Models;
using EmployeeManagement.Core.Common;

namespace EmployeeManagement.Application.Interfaces;

public interface IDesignationService
{
    Task<PagedResult<DesignationDto>> GetPagedAsync(
        DesignationQuery query,
        CancellationToken cancellationToken = default);

    Task<DesignationDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LookupDto>> GetLookupAsync(
        string? search = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);
}
