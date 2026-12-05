using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Application.Models;
using EmployeeManagement.Core.Common;

namespace EmployeeManagement.Application.Interfaces;

public interface IDepartmentService
{
    Task<PagedResult<DepartmentDto>> GetPagedAsync(
        DepartmentQuery query,
        CancellationToken cancellationToken = default);

    Task<DepartmentDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LookupDto>> GetLookupAsync(
        string? search = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default);
}
