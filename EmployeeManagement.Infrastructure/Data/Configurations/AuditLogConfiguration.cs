using EmployeeManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Data.Configurations;

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs", table =>
        {
            table.HasCheckConstraint(
                "ck_audit_logs_action_type",
                "action_type IN ('Create', 'Update', 'Delete', 'Restore', 'Login', 'Logout', 'PasswordChange', 'PermissionChange', 'PayrollProcess')");
        });

        builder.HasKey(auditLog => auditLog.Id);
        builder.Property(auditLog => auditLog.Id).UseIdentityByDefaultColumn();

        builder.Property(auditLog => auditLog.UserId)
            .HasMaxLength(450);

        builder.Property(auditLog => auditLog.UserName)
            .HasMaxLength(256);

        builder.Property(auditLog => auditLog.ActionType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(auditLog => auditLog.EntityName)
            .HasMaxLength(100);

        builder.Property(auditLog => auditLog.EntityId)
            .HasMaxLength(100);

        builder.Property(auditLog => auditLog.OldValues)
            .HasColumnType("jsonb");

        builder.Property(auditLog => auditLog.NewValues)
            .HasColumnType("jsonb");

        builder.Property(auditLog => auditLog.IpAddress)
            .HasColumnType("inet");

        builder.Property(auditLog => auditLog.UserAgent)
            .HasMaxLength(500);

        builder.Property(auditLog => auditLog.CorrelationId)
            .HasColumnType("uuid");

        builder.Property(auditLog => auditLog.TimestampUtc)
            .HasDefaultValueSql("now()");

        builder.HasIndex(auditLog => auditLog.TimestampUtc)
            .IsDescending()
            .HasDatabaseName("ix_audit_logs_timestamp_utc");

        builder.HasIndex(auditLog => new { auditLog.EntityName, auditLog.EntityId })
            .HasDatabaseName("ix_audit_logs_entity");

        builder.HasIndex(auditLog => auditLog.UserId)
            .HasDatabaseName("ix_audit_logs_user_id");
    }
}
