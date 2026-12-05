using System.Net;
using EmployeeManagement.Core.Enums;

namespace EmployeeManagement.Core.Entities;

public sealed class AuditLog
{
    public long Id { get; set; }

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public AuditActionType ActionType { get; set; }

    public string? EntityName { get; set; }

    public string? EntityId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public IPAddress? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public Guid? CorrelationId { get; set; }

    public DateTime TimestampUtc { get; set; }
}
