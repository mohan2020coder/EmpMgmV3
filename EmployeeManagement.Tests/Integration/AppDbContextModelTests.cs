using EmployeeManagement.Core.Entities;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Tests.Integration;

public sealed class AppDbContextModelTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AppDbContextModelTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("Database:CheckOnStartup", "false");
            builder.UseSetting("ConnectionStrings:DefaultConnection", string.Empty);
        });
    }

    [Fact]
    public void Model_MapsPhase2EntitiesToSnakeCaseTables()
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var model = dbContext.GetService<IDesignTimeModel>().Model;

        Assert.Equal("departments", model.FindEntityType(typeof(Department))!.GetTableName());
        Assert.Equal("designations", model.FindEntityType(typeof(Designation))!.GetTableName());
        Assert.Equal("employees", model.FindEntityType(typeof(Employee))!.GetTableName());
        Assert.Equal("audit_logs", model.FindEntityType(typeof(AuditLog))!.GetTableName());

        var employee = model.FindEntityType(typeof(Employee))!;

        Assert.Equal("employee_code", employee.FindProperty(nameof(Employee.EmployeeCode))!.GetColumnName());
        Assert.Equal("department_id", employee.FindProperty(nameof(Employee.DepartmentId))!.GetColumnName());
        Assert.Equal("reporting_manager_id", employee.FindProperty(nameof(Employee.ReportingManagerId))!.GetColumnName());
        Assert.Equal(typeof(string), employee.FindProperty(nameof(Employee.Gender))!.GetProviderClrType());
        Assert.True(employee.FindProperty("xmin")!.IsConcurrencyToken);
        Assert.NotEmpty(employee.GetDeclaredQueryFilters());
    }

    [Fact]
    public void Model_ContainsPhase2ConstraintsIndexesAndSequence()
    {
        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var model = dbContext.GetService<IDesignTimeModel>().Model;

        var department = model.FindEntityType(typeof(Department))!;
        var employee = model.FindEntityType(typeof(Employee))!;

        var departmentNameIndex = department.GetIndexes()
            .Single(index => index.GetDatabaseName() == "ux_departments_name");
        Assert.True(departmentNameIndex.IsUnique);
        Assert.Equal("is_deleted = false", departmentNameIndex.GetFilter());

        var employeeEmailIndex = employee.GetIndexes()
            .Single(index => index.GetDatabaseName() == "ux_employees_email");
        Assert.True(employeeEmailIndex.IsUnique);

        Assert.Contains(
            employee.GetCheckConstraints(),
            constraint => constraint.Name == "ck_employees_salary_non_negative");
        Assert.Contains(
            employee.GetCheckConstraints(),
            constraint => constraint.Name == "ck_employees_reporting_manager_not_self");

        Assert.NotNull(model.FindSequence("employee_code_seq"));
    }
}
