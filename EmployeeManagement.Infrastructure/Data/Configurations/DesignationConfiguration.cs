using EmployeeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Data.Configurations;

public sealed class DesignationConfiguration : IEntityTypeConfiguration<Designation>
{
    public void Configure(EntityTypeBuilder<Designation> builder)
    {
        builder.ToTable("designations", table =>
        {
            table.HasCheckConstraint(
                "ck_designations_parent_not_self",
                "parent_designation_id <> id");
        });

        builder.HasKey(designation => designation.Id);
        builder.Property(designation => designation.Id).UseIdentityByDefaultColumn();

        builder.Property(designation => designation.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(designation => designation.Title)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(designation => designation.Description)
            .HasMaxLength(500);

        builder.Property(designation => designation.Level)
            .HasColumnType("smallint");

        builder.Property(designation => designation.IsActive)
            .HasDefaultValue(true);

        builder.Property(designation => designation.CreatedAtUtc)
            .HasDefaultValueSql("now()");

        builder.Property(designation => designation.CreatedBy)
            .HasMaxLength(450);

        builder.Property(designation => designation.UpdatedBy)
            .HasMaxLength(450);

        builder.Property(designation => designation.IsDeleted)
            .HasDefaultValue(false);

        builder.Property(designation => designation.DeletedBy)
            .HasMaxLength(450);

        builder.HasIndex(designation => designation.Code)
            .IsUnique()
            .HasDatabaseName("ux_designations_code");

        builder.HasIndex(designation => designation.Title)
            .IsUnique()
            .HasFilter("is_deleted = false")
            .HasDatabaseName("ux_designations_title");

        builder.HasIndex(designation => designation.ParentDesignationId)
            .HasDatabaseName("ix_designations_parent_designation_id");

        builder.HasIndex(designation => designation.IsActive)
            .HasDatabaseName("ix_designations_is_active");

        builder.HasOne(designation => designation.ParentDesignation)
            .WithMany(parent => parent.ChildDesignations)
            .HasForeignKey(designation => designation.ParentDesignationId)
            .HasConstraintName("fk_designations_designations_parent_designation_id")
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(designation => !designation.IsDeleted);

        builder.Property<uint>("xmin").IsRowVersion();
    }
}
