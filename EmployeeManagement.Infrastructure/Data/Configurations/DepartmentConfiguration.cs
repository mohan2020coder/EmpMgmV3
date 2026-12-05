using EmployeeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Data.Configurations;

public sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");

        builder.HasKey(department => department.Id);
        builder.Property(department => department.Id).UseIdentityByDefaultColumn();

        builder.Property(department => department.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(department => department.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(department => department.Description)
            .HasMaxLength(500);

        builder.Property(department => department.IsActive)
            .HasDefaultValue(true);

        builder.Property(department => department.CreatedAtUtc)
            .HasDefaultValueSql("now()");

        builder.Property(department => department.CreatedBy)
            .HasMaxLength(450);

        builder.Property(department => department.UpdatedBy)
            .HasMaxLength(450);

        builder.Property(department => department.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(department => department.DeletedBy)
            .HasMaxLength(450);

        builder.HasIndex(department => department.Code)
            .IsUnique()
            .HasDatabaseName("ux_departments_code");

        builder.HasIndex(department => department.Name)
            .IsUnique()
            .HasFilter("is_deleted = false")
            .HasDatabaseName("ux_departments_name");

        builder.HasIndex(department => department.HeadEmployeeId)
            .HasDatabaseName("ix_departments_head_employee_id");

        builder.HasIndex(department => department.IsActive)
            .HasDatabaseName("ix_departments_is_active");

        builder.HasOne(department => department.HeadEmployee)
            .WithMany()
            .HasForeignKey(department => department.HeadEmployeeId)
            .HasConstraintName("fk_departments_employees_head_employee_id")
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(department => !department.IsDeleted);

        builder.Property<uint>("xmin").IsRowVersion();
    }
}
