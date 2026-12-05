using System.Linq.Expressions;
using EmployeeManagement.Application.Common.Mappings;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Models;
using EmployeeManagement.Core.Common;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Exceptions;
using EmployeeManagement.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services;

public sealed class EmployeeService : IEmployeeService
{
    private static readonly Expression<Func<Employee, object?>>[] DetailIncludes =
    {
        employee => employee.Department,
        employee => employee.Designation,
        employee => employee.ReportingManager
    };

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        IUnitOfWork unitOfWork,
        ILogger<EmployeeService> logger)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(logger);

        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<PagedResult<EmployeeDto>> GetPagedAsync(
        EmployeeQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        query.Normalize();

        var term = query.Search?.Trim().ToLowerInvariant();
        var departmentId = query.DepartmentId;
        var designationId = query.DesignationId;
        var employmentStatus = query.EmploymentStatus;

        Expression<Func<Employee, bool>> predicate = employee =>
            (string.IsNullOrEmpty(term) ||
             employee.EmployeeCode.ToLower().Contains(term) ||
             employee.FirstName.ToLower().Contains(term) ||
             (employee.MiddleName != null && employee.MiddleName.ToLower().Contains(term)) ||
             employee.LastName.ToLower().Contains(term) ||
             employee.Email.ToLower().Contains(term)) &&
            (!departmentId.HasValue || employee.DepartmentId == departmentId.Value) &&
            (!designationId.HasValue || employee.DesignationId == designationId.Value) &&
            (!employmentStatus.HasValue || employee.EmploymentStatus == employmentStatus.Value);

        var page = await _unitOfWork.Employees.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            predicate,
            employees => employees.OrderBy(employee => employee.LastName)
                .ThenBy(employee => employee.FirstName),
            DetailIncludes,
            cancellationToken);

        _logger.LogDebug(
            "Loaded {EmployeeCount} employees for page {PageNumber}.",
            page.Items.Count,
            page.PageNumber);

        return new PagedResult<EmployeeDto>(
            page.Items.Select(employee => employee.ToDto()).ToList(),
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }

    public async Task<EmployeeDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var employee = await _unitOfWork.Employees.GetByIdWithIncludesAsync(
            id,
            DetailIncludes,
            cancellationToken);

        if (employee is null)
        {
            throw new NotFoundException(nameof(Employee), id);
        }

        return employee.ToDto();
    }

    public async Task<IReadOnlyList<LookupDto>> GetLookupAsync(
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var term = search?.Trim().ToLowerInvariant();

        Expression<Func<Employee, bool>> predicate = employee =>
            string.IsNullOrEmpty(term) ||
            employee.EmployeeCode.ToLower().Contains(term) ||
            employee.FirstName.ToLower().Contains(term) ||
            (employee.MiddleName != null && employee.MiddleName.ToLower().Contains(term)) ||
            employee.LastName.ToLower().Contains(term) ||
            employee.Email.ToLower().Contains(term);

        var page = await _unitOfWork.Employees.GetPagedAsync(
            1,
            20,
            predicate,
            employees => employees.OrderBy(employee => employee.LastName)
                .ThenBy(employee => employee.FirstName),
            cancellationToken: cancellationToken);

        return page.Items
            .Select(employee => new LookupDto(
                employee.Id,
                $"{employee.EmployeeCode} - {employee.ToDisplayName()}"))
            .ToList();
    }
}
