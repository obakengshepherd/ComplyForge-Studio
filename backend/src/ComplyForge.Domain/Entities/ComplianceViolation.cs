namespace ComplyForge.Domain.Entities;

/// <summary>
/// Represents a compliance violation detected by the system
/// </summary>
public class ComplianceViolation
{
    public Guid Id { get; set; }
    public Guid RuleId { get; set; }
    public ComplianceRule Rule { get; set; } = null!;
    public Guid EntityId { get; set; } // The entity that violated (transaction, customer, etc.)
    public string EntityType { get; set; } = string.Empty;
    public ViolationStatus Status { get; set; }
    public string ViolationDetails { get; set; } = string.Empty;
    public string EvidenceData { get; set; } = string.Empty; // JSON snapshot
    public RuleSeverity Severity { get; set; }
    public DateTime DetectedAt { get; set; }
    public string DetectedBy { get; set; } = string.Empty; // System or User
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }
    public string? ResolutionNotes { get; set; }
    public bool RequiresRegulatorNotification { get; set; }
    public DateTime? NotifiedAt { get; set; }
    
    public ICollection<ViolationWorkflowStep> WorkflowSteps { get; set; } = new List<ViolationWorkflowStep>();
    public ICollection<AuditTrailEntry> AuditTrail { get; set; } = new List<AuditTrailEntry>();
}
