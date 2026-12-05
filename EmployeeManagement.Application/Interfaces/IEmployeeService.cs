using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Models;
using EmployeeManagement.Core.Common;

namespace EmployeeManagement.Application.Interfaces;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> GetPagedAsync(
        EmployeeQuery query,
        CancellationToken cancellationToken = default);

    Task<EmployeeDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LookupDto>> GetLookupAsync(
        string? search = null,
        CancellationToken cancellationToken = default);
}
