namespace ComplyForge.Domain.Entities;

/// <summary>
/// Represents an entry in the audit trail for compliance tracking
/// </summary>
public class AuditTrailEntry
{
    public Guid Id { get; set; }
    public string EntityType { get; set; } = string.Empty; // Report, Violation, Rule, etc.
    public Guid EntityId { get; set; }
    public AuditAction Action { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public DateTime PerformedAt { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? PreviousState { get; set; } // JSON snapshot
    public string? NewState { get; set; } // JSON snapshot
    public string? ChangeReason { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}
