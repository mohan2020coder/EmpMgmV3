using EmployeeManagement.Application.Models;
using EmployeeManagement.Application.Services;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Exceptions;
using EmployeeManagement.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmployeeManagement.Tests.Unit;

public sealed class DepartmentServiceTests
{
    [Fact]
    public async Task GetPagedAsync_FiltersSearchesAndReturnsPagedResults()
    {
        var unitOfWork = new InMemoryUnitOfWork(
            departments: new[]
            {
                CreateDepartment(1, "HR", "Human Resources", headEmployeeId: 10),
                CreateDepartment(2, "ENG", "Engineering", isActive: false),
                CreateDepartment(3, "FIN", "Finance")
            });

        var service = new DepartmentService(
            unitOfWork,
            NullLogger<DepartmentService>.Instance);

        var query = new DepartmentQuery
        {
            Search = "resource",
            PageNumber = 1,
            PageSize = 10
        };

        var result = await service.GetPagedAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal("Human Resources", result.Items[0].Name);
        Assert.Equal("Ada Lovelace", result.Items[0].HeadEmployeeName);
    }

    [Fact]
    public async Task GetPagedAsync_AppliesActiveFilter()
    {
        var unitOfWork = new InMemoryUnitOfWork(
            departments: new[]
            {
                CreateDepartment(1, "HR", "Human Resources"),
                CreateDepartment(2, "ENG", "Engineering", isActive: false)
            });

        var service = new DepartmentService(
            unitOfWork,
            NullLogger<DepartmentService>.Instance);

        var query = new DepartmentQuery
        {
            IsActive = false
        };

        var result = await service.GetPagedAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Engineering", result.Items[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDepartmentWithHeadName()
    {
        var unitOfWork = new InMemoryUnitOfWork(
            departments: new[]
            {
                CreateDepartment(1, "HR", "Human Resources", headEmployeeId: 10)
            });

        var service = new DepartmentService(
            unitOfWork,
            NullLogger<DepartmentService>.Instance);

        var department = await service.GetByIdAsync(1);

        Assert.Equal("HR", department.Code);
        Assert.Equal(10, department.HeadEmployeeId);
        Assert.Equal("Ada Lovelace", department.HeadEmployeeName);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundForUnknownId()
    {
        var unitOfWork = new InMemoryUnitOfWork();
        var service = new DepartmentService(
            unitOfWork,
            NullLogger<DepartmentService>.Instance);

        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => service.GetByIdAsync(999));

        Assert.Contains("Department", exception.Message);
        Assert.Contains("999", exception.Message);
    }

    [Fact]
    public async Task GetLookupAsync_ReturnsOnlyActiveDepartmentsWhenRequested()
    {
        var unitOfWork = new InMemoryUnitOfWork(
            departments: new[]
            {
                CreateDepartment(1, "HR", "Human Resources"),
                CreateDepartment(2, "ENG", "Engineering", isActive: false)
            });

        var service = new DepartmentService(
            unitOfWork,
            NullLogger<DepartmentService>.Instance);

        var lookup = await service.GetLookupAsync(activeOnly: true);

        Assert.Single(lookup);
        Assert.Equal("Human Resources", lookup[0].Text);
    }

    private static Department CreateDepartment(
        int id,
        string code,
        string name,
        bool isActive = true,
        int? headEmployeeId = null)
    {
        var department = new Department
        {
            Id = id,
            Code = code,
            Name = name,
            IsActive = isActive,
            HeadEmployeeId = headEmployeeId
        };

        if (headEmployeeId.HasValue)
        {
            department.HeadEmployee = new Employee
            {
                Id = headEmployeeId.Value,
                EmployeeCode = "EMP-001",
                FirstName = "Ada",
                LastName = "Lovelace",
                Email = "ada@example.com",
                Phone = "555-0100",
                DepartmentId = id,
                DesignationId = 1,
                JoiningDate = new DateOnly(2020, 1, 1)
            };
        }

        return department;
    }
}
