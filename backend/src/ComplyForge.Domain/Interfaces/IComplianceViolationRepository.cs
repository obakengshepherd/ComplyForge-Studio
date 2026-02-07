namespace ComplyForge.Domain.Interfaces;

using ComplyForge.Domain.Entities;

/// <summary>
/// Repository interface for ComplianceViolation entities
/// </summary>
public interface IComplianceViolationRepository
{
    Task<ComplianceViolation?> GetByIdAsync(Guid id);
    Task<IEnumerable<ComplianceViolation>> GetByRuleIdAsync(Guid ruleId);
    Task<IEnumerable<ComplianceViolation>> GetByStatusAsync(ViolationStatus status);
    Task<IEnumerable<ComplianceViolation>> GetOpenViolationsAsync();
    Task<IEnumerable<ComplianceViolation>> GetViolationsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<ComplianceViolation> AddAsync(ComplianceViolation violation);
    Task UpdateAsync(ComplianceViolation violation);
    Task<int> GetViolationCountByFrameworkAsync(RegulatoryFramework framework);
    Task<Dictionary<RuleSeverity, int>> GetViolationCountsBySeverityAsync();
}
