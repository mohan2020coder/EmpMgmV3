using EmployeeManagement.Application.DTOs.Employees;
using EmployeeManagement.Application.Models;
using EmployeeManagement.Application.Services;
using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Enums;
using EmployeeManagement.Core.Exceptions;
using EmployeeManagement.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace EmployeeManagement.Tests.Unit;

public sealed class EmployeeServiceTests
{
    [Fact]
    public async Task GetPagedAsync_FiltersByDepartmentAndMapsDisplayFields()
    {
        var (unitOfWork, employees) = CreateUnitOfWork();
        var service = new EmployeeService(
            unitOfWork,
            NullLogger<EmployeeService>.Instance);

        var query = new EmployeeQuery
        {
            DepartmentId = 1
        };

        var result = await service.GetPagedAsync(query);

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, employee => Assert.Equal("Engineering", employee.DepartmentName));
        Assert.All(result.Items, employee => Assert.Equal("Software Engineer", employee.DesignationTitle));
        Assert.Contains(result.Items, employee => employee.ReportingManagerName == "Grace Hopper");

        Assert.Equal(3, employees.Count);
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByStatusAndSearch()
    {
        var (unitOfWork, _) = CreateUnitOfWork();
        var service = new EmployeeService(
            unitOfWork,
            NullLogger<EmployeeService>.Instance);

        var query = new EmployeeQuery
        {
            Search = "ada",
            EmploymentStatus = EmploymentStatus.Active
        };

        var result = await service.GetPagedAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal("Ada Lovelace", result.Items[0].FullName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMappedEmployee()
    {
        var (unitOfWork, _) = CreateUnitOfWork();
        var service = new EmployeeService(
            unitOfWork,
            NullLogger<EmployeeService>.Instance);

        var employee = await service.GetByIdAsync(1);

        Assert.Equal("EMP-001", employee.EmployeeCode);
        Assert.Equal("Ada Lovelace", employee.FullName);
        Assert.Equal("Engineering", employee.DepartmentName);
        Assert.Equal("Software Engineer", employee.DesignationTitle);
        Assert.Null(typeof(EmployeeDto).GetProperty("Salary"));
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNotFoundForUnknownId()
    {
        var (unitOfWork, _) = CreateUnitOfWork();
        var service = new EmployeeService(
            unitOfWork,
            NullLogger<EmployeeService>.Instance);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(999));
    }

    [Fact]
    public async Task GetLookupAsync_FormatsEmployeeCodeAndDisplayName()
    {
        var (unitOfWork, _) = CreateUnitOfWork();
        var service = new EmployeeService(
            unitOfWork,
            NullLogger<EmployeeService>.Instance);

        var lookup = await service.GetLookupAsync("ada");

        var item = Assert.Single(lookup);
        Assert.Equal("EMP-001 - Ada Lovelace", item.Text);
    }

    private static (InMemoryUnitOfWork UnitOfWork, List<Employee> Employees) CreateUnitOfWork()
    {
        var engineering = new Department
        {
            Id = 1,
            Code = "ENG",
            Name = "Engineering"
        };

        var operations = new Department
        {
            Id = 2,
            Code = "OPS",
            Name = "Operations"
        };

        var engineer = new Designation
        {
            Id = 1,
            Code = "SE",
            Title = "Software Engineer"
        };

        var manager = new Designation
        {
            Id = 2,
            Code = "EM",
            Title = "Engineering Manager"
        };

        var grace = new Employee
        {
            Id = 10,
            EmployeeCode = "EMP-010",
            FirstName = "Grace",
            LastName = "Hopper",
            Email = "grace@example.com",
            Phone = "555-0110",
            DepartmentId = 1,
            DesignationId = 2,
            JoiningDate = new DateOnly(2018, 1, 1),
            EmploymentStatus = EmploymentStatus.Active,
            Department = engineering,
            Designation = manager
        };

        var ada = new Employee
        {
            Id = 1,
            EmployeeCode = "EMP-001",
            FirstName = "Ada",
            LastName = "Lovelace",
            Email = "ada@example.com",
            Phone = "555-0100",
            DepartmentId = 1,
            DesignationId = 1,
            ReportingManagerId = 10,
            JoiningDate = new DateOnly(2020, 1, 1),
            EmploymentStatus = EmploymentStatus.Active,
            Department = engineering,
            Designation = engineer,
            ReportingManager = grace
        };

        var alan = new Employee
        {
            Id = 2,
            EmployeeCode = "EMP-002",
            FirstName = "Alan",
            LastName = "Turing",
            Email = "alan@example.com",
            Phone = "555-0101",
            DepartmentId = 1,
            DesignationId = 1,
            ReportingManagerId = 10,
            JoiningDate = new DateOnly(2021, 1, 1),
            EmploymentStatus = EmploymentStatus.Resigned,
            Department = engineering,
            Designation = engineer,
            ReportingManager = grace
        };

        var katherine = new Employee
        {
            Id = 3,
            EmployeeCode = "EMP-003",
            FirstName = "Katherine",
            LastName = "Johnson",
            Email = "katherine@example.com",
            Phone = "555-0102",
            DepartmentId = 2,
            DesignationId = 2,
            JoiningDate = new DateOnly(2019, 1, 1),
            EmploymentStatus = EmploymentStatus.Active,
            Department = operations,
            Designation = manager
        };

        var employees = new List<Employee> { ada, alan, katherine };

        return (
            new InMemoryUnitOfWork(
                departments: new[] { engineering, operations },
                designations: new[] { engineer, manager },
                employees: employees),
            employees);
    }
}
