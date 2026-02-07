namespace ComplyForge.Domain.Entities;

/// <summary>
/// Represents a step in a violation remediation workflow
/// </summary>
public class ViolationWorkflowStep
{
    public Guid Id { get; set; }
    public Guid ViolationId { get; set; }
    public ComplianceViolation Violation { get; set; } = null!;
    public int StepOrder { get; set; }
    public string StepName { get; set; } = string.Empty;
    public WorkflowStepStatus Status { get; set; }
    public string? AssignedTo { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
    public string? Notes { get; set; }
    public bool RequiresApproval { get; set; }
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
}
