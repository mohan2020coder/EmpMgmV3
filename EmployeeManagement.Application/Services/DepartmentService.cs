using System.Linq.Expressions;
using EmployeeManagement.Application.Common.Mappings;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Departments;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Models;
using EmployeeManagement.Core.Common;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Exceptions;
using EmployeeManagement.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services;

public sealed class DepartmentService : IDepartmentService
{
    private static readonly Expression<Func<Department, object?>>[] DetailIncludes =
    {
        department => department.HeadEmployee
    };

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DepartmentService> _logger;

    public DepartmentService(
        IUnitOfWork unitOfWork,
        ILogger<DepartmentService> logger)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(logger);

        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<PagedResult<DepartmentDto>> GetPagedAsync(
        DepartmentQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        query.Normalize();

        var term = query.Search?.Trim().ToLowerInvariant();
        var isActive = query.IsActive;

        Expression<Func<Department, bool>> predicate = department =>
            (string.IsNullOrEmpty(term) ||
             department.Code.ToLower().Contains(term) ||
             department.Name.ToLower().Contains(term)) &&
            (!isActive.HasValue || department.IsActive == isActive.Value);

        var page = await _unitOfWork.Departments.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            predicate,
            departments => departments.OrderBy(department => department.Name)
                .ThenBy(department => department.Code),
            cancellationToken: cancellationToken);

        _logger.LogDebug(
            "Loaded {DepartmentCount} departments for page {PageNumber}.",
            page.Items.Count,
            page.PageNumber);

        return new PagedResult<DepartmentDto>(
            page.Items.Select(department => department.ToDto()).ToList(),
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }

    public async Task<DepartmentDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Departments.GetByIdWithIncludesAsync(
            id,
            DetailIncludes,
            cancellationToken);

        if (department is null)
        {
            throw new NotFoundException(nameof(Department), id);
        }

        return department.ToDto();
    }

    public async Task<IReadOnlyList<LookupDto>> GetLookupAsync(
        string? search = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var term = search?.Trim().ToLowerInvariant();

        Expression<Func<Department, bool>> predicate = department =>
            (!activeOnly || department.IsActive) &&
            (string.IsNullOrEmpty(term) ||
             department.Code.ToLower().Contains(term) ||
             department.Name.ToLower().Contains(term));

        var page = await _unitOfWork.Departments.GetPagedAsync(
            1,
            20,
            predicate,
            departments => departments.OrderBy(department => department.Name),
            cancellationToken: cancellationToken);

        return page.Items
            .Select(department => new LookupDto(department.Id, department.Name))
            .ToList();
    }
}
