namespace ComplyForge.Domain.Interfaces;

using ComplyForge.Domain.Entities;

/// <summary>
/// Repository interface for ComplianceRule entities
/// </summary>
public interface IComplianceRuleRepository
{
    Task<ComplianceRule?> GetByIdAsync(Guid id);
    Task<ComplianceRule?> GetByRuleCodeAsync(string ruleCode);
    Task<IEnumerable<ComplianceRule>> GetActiveRulesAsync();
    Task<IEnumerable<ComplianceRule>> GetRulesByFrameworkAsync(RegulatoryFramework framework);
    Task<IEnumerable<ComplianceRule>> GetRulesBySeverityAsync(RuleSeverity severity);
    Task<ComplianceRule> AddAsync(ComplianceRule rule);
    Task UpdateAsync(ComplianceRule rule);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(string ruleCode);
}
