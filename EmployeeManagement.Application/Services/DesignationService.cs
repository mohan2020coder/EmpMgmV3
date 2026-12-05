using System.Linq.Expressions;
using EmployeeManagement.Application.Common.Mappings;
using EmployeeManagement.Application.DTOs.Common;
using EmployeeManagement.Application.DTOs.Designations;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Models;
using EmployeeManagement.Core.Common;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Exceptions;
using EmployeeManagement.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace EmployeeManagement.Application.Services;

public sealed class DesignationService : IDesignationService
{
    private static readonly Expression<Func<Designation, object?>>[] DetailIncludes =
    {
        designation => designation.ParentDesignation
    };

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DesignationService> _logger;

    public DesignationService(
        IUnitOfWork unitOfWork,
        ILogger<DesignationService> logger)
    {
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(logger);

        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<PagedResult<DesignationDto>> GetPagedAsync(
        DesignationQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        query.Normalize();

        var term = query.Search?.Trim().ToLowerInvariant();
        var isActive = query.IsActive;

        Expression<Func<Designation, bool>> predicate = designation =>
            (string.IsNullOrEmpty(term) ||
             designation.Code.ToLower().Contains(term) ||
             designation.Title.ToLower().Contains(term)) &&
            (!isActive.HasValue || designation.IsActive == isActive.Value);

        var page = await _unitOfWork.Designations.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            predicate,
            designations => designations.OrderBy(designation => designation.Title)
                .ThenBy(designation => designation.Code),
            cancellationToken: cancellationToken);

        _logger.LogDebug(
            "Loaded {DesignationCount} designations for page {PageNumber}.",
            page.Items.Count,
            page.PageNumber);

        return new PagedResult<DesignationDto>(
            page.Items.Select(designation => designation.ToDto()).ToList(),
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }

    public async Task<DesignationDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var designation = await _unitOfWork.Designations.GetByIdWithIncludesAsync(
            id,
            DetailIncludes,
            cancellationToken);

        if (designation is null)
        {
            throw new NotFoundException(nameof(Designation), id);
        }

        return designation.ToDto();
    }

    public async Task<IReadOnlyList<LookupDto>> GetLookupAsync(
        string? search = null,
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var term = search?.Trim().ToLowerInvariant();

        Expression<Func<Designation, bool>> predicate = designation =>
            (!activeOnly || designation.IsActive) &&
            (string.IsNullOrEmpty(term) ||
             designation.Code.ToLower().Contains(term) ||
             designation.Title.ToLower().Contains(term));

        var page = await _unitOfWork.Designations.GetPagedAsync(
            1,
            20,
            predicate,
            designations => designations.OrderBy(designation => designation.Title),
            cancellationToken: cancellationToken);

        return page.Items
            .Select(designation => new LookupDto(designation.Id, designation.Title))
            .ToList();
    }
}
