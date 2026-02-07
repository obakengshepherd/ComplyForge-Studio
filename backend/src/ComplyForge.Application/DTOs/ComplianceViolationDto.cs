using ComplyForge.Domain.Entities;

namespace ComplyForge.Application.DTOs;

public class ComplianceViolationDto
{
    public Guid Id { get; set; }
    public Guid RuleId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ViolationDetails { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public DateTime DetectedAt { get; set; }
    public string DetectedBy { get; set; } = string.Empty;
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }
    public string? ResolutionNotes { get; set; }
    public bool RequiresRegulatorNotification { get; set; }
    public List<ViolationWorkflowStepDto>? WorkflowSteps { get; set; }
}

public class ViolationWorkflowStepDto
{
    public Guid Id { get; set; }
    public int StepOrder { get; set; }
    public string StepName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Notes { get; set; }
}

public class ResolveViolationDto
{
    public ViolationStatus NewStatus { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;
    public string ResolvedBy { get; set; } = string.Empty;
}

public class ViolationsDashboardDto
{
    public int TotalViolations { get; set; }
    public int OpenViolations { get; set; }
    public int CriticalViolations { get; set; }
    public int ResolvedViolations { get; set; }
    public Dictionary<string, int> ViolationsByFramework { get; set; } = new();
    public Dictionary<string, int> ViolationsBySeverity { get; set; } = new();
    public Dictionary<string, int> ViolationsByStatus { get; set; } = new();
    public List<RecentViolationDto> RecentViolations { get; set; } = new();
}

public class RecentViolationDto
{
    public Guid Id { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DetectedAt { get; set; }
}
