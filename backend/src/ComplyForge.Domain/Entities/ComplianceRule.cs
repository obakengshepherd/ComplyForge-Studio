namespace ComplyForge.Domain.Entities;

/// <summary>
/// Represents a compliance rule in the system
/// </summary>
public class ComplianceRule
{
    public Guid Id { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RegulatoryFramework Framework { get; set; }
    public RuleSeverity Severity { get; set; }
    public string RuleExpression { get; set; } = string.Empty; // JSON-based rule logic
    public bool IsActive { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<ComplianceViolation> Violations { get; set; } = new List<ComplianceViolation>();
    public ICollection<RuleExecution> Executions { get; set; } = new List<RuleExecution>();
}
