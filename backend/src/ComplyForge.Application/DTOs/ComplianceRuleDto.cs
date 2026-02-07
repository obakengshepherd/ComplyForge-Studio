using ComplyForge.Domain.Entities;

namespace ComplyForge.Application.DTOs;

public class ComplianceRuleDto
{
    public Guid Id { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Framework { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string RuleExpression { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime EffectiveDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateComplianceRuleDto
{
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string Description { get; set;}
    public RegulatoryFramework Framework { get; set; }
    public RuleSeverity Severity { get; set; }
    public string RuleExpression { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
}

public class UpdateComplianceRuleDto
{
    public string? RuleName { get; set; }
    public string? Description { get; set; }
    public RuleSeverity? Severity { get; set; }
    public string? RuleExpression { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? ExpiryDate { get; set; }
}
