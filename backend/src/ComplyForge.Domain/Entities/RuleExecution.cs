namespace ComplyForge.Domain.Entities;

/// <summary>
/// Represents execution of a compliance rule
/// </summary>
public class RuleExecution
{
    public Guid Id { get; set; }
    public Guid RuleId { get; set; }
    public ComplianceRule Rule { get; set; } = null!;
    public DateTime ExecutedAt { get; set; }
    public string ExecutionContext { get; set; } = string.Empty; // Batch, Realtime, Manual
    public int EntitiesEvaluated { get; set; }
    public int ViolationsDetected { get; set; }
    public TimeSpan ExecutionDuration { get; set; }
    public bool WasSuccessful { get; set; }
    public string? ErrorMessage { get; set; }
    public string ExecutionMetadataJson { get; set; } = string.Empty;
}
