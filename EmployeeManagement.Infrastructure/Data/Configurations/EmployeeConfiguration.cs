using EmployeeManagement.Core.Entities;
using EmployeeManagement.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Data.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("employees", table =>
        {
            table.HasCheckConstraint(
                "ck_employees_reporting_manager_not_self",
                "reporting_manager_id <> id");

            table.HasCheckConstraint(
                "ck_employees_salary_non_negative",
                "salary >= 0");

            table.HasCheckConstraint(
                "ck_employees_gender",
                "gender IN ('Male', 'Female', 'Other', 'PreferNotToSay')");

            table.HasCheckConstraint(
                "ck_employees_employment_type",
                "employment_type IN ('FullTime', 'PartTime', 'Contract', 'Intern', 'Temporary')");

            table.HasCheckConstraint(
                "ck_employees_employment_status",
                "employment_status IN ('Active', 'Probation', 'OnLeave', 'Suspended', 'Resigned', 'Terminated', 'Retired')");
        });

        builder.HasKey(employee => employee.Id);
        builder.Property(employee => employee.Id).UseIdentityByDefaultColumn();

        builder.Property(employee => employee.EmployeeCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(employee => employee.FirstName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(employee => employee.MiddleName)
            .HasMaxLength(50);

        builder.Property(employee => employee.LastName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(employee => employee.DateOfBirth)
            .HasColumnType("date");

        builder.Property(employee => employee.Gender)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(employee => employee.Email)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(employee => employee.Phone)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(employee => employee.AlternatePhone)
            .HasMaxLength(30);

        builder.Property(employee => employee.Address)
            .HasMaxLength(500);

        builder.Property(employee => employee.City)
            .HasMaxLength(100);

        builder.Property(employee => employee.State)
            .HasMaxLength(100);

        builder.Property(employee => employee.Country)
            .HasMaxLength(100);

        builder.Property(employee => employee.PostalCode)
            .HasMaxLength(20);

        builder.Property(employee => employee.JoiningDate)
            .HasColumnType("date");

        builder.Property(employee => employee.EmploymentType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(employee => employee.EmploymentStatus)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(EmploymentStatus.Active)
            .IsRequired();

        builder.Property(employee => employee.Salary)
            .HasPrecision(18, 2);

        builder.Property(employee => employee.CreatedAtUtc)
            .HasDefaultValueSql("now()");

        builder.Property(employee => employee.CreatedBy)
            .HasMaxLength(450);

        builder.Property(employee => employee.UpdatedBy)
            .HasMaxLength(450);

        builder.Property(employee => employee.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(employee => employee.DeletedBy)
            .HasMaxLength(450);

        builder.HasIndex(employee => employee.EmployeeCode)
            .IsUnique()
            .HasDatabaseName("ux_employees_employee_code");

        builder.HasIndex(employee => employee.Email)
            .IsUnique()
            .HasDatabaseName("ux_employees_email");

        builder.HasIndex(employee => employee.DepartmentId)
            .HasDatabaseName("ix_employees_department_id");

        builder.HasIndex(employee => employee.DesignationId)
            .HasDatabaseName("ix_employees_designation_id");

        builder.HasIndex(employee => employee.ReportingManagerId)
            .HasDatabaseName("ix_employees_reporting_manager_id");

        builder.HasIndex(employee => employee.EmploymentStatus)
            .HasDatabaseName("ix_employees_employment_status");

        builder.HasIndex(employee => new { employee.LastName, employee.FirstName })
            .HasDatabaseName("ix_employees_last_first_name");

        builder.HasIndex(employee => employee.JoiningDate)
            .HasDatabaseName("ix_employees_joining_date");

        builder.HasOne(employee => employee.Department)
            .WithMany(department => department.Employees)
            .HasForeignKey(employee => employee.DepartmentId)
            .HasConstraintName("fk_employees_departments_department_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(employee => employee.Designation)
            .WithMany(designation => designation.Employees)
            .HasForeignKey(employee => employee.DesignationId)
            .HasConstraintName("fk_employees_designations_designation_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(employee => employee.ReportingManager)
            .WithMany(manager => manager.DirectReports)
            .HasForeignKey(employee => employee.ReportingManagerId)
            .HasConstraintName("fk_employees_employees_reporting_manager_id")
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(employee => !employee.IsDeleted);

        builder.Property<uint>("xmin").IsRowVersion();
    }
}
