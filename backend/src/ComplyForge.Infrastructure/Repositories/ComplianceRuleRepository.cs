using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComplyForge.Infrastructure.Repositories;

public class ComplianceRuleRepository : IComplianceRuleRepository
{
    private readonly ComplyForgeDbContext _context;

    public ComplianceRuleRepository(ComplyForgeDbContext context)
    {
        _context = context;
    }

    public async Task<ComplianceRule?> GetByIdAsync(Guid id)
    {
        return await _context.ComplianceRules
            .Include(r => r.Violations)
            .Include(r => r.Executions)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<ComplianceRule?> GetByRuleCodeAsync(string ruleCode)
    {
        return await _context.ComplianceRules
            .FirstOrDefaultAsync(r => r.RuleCode == ruleCode);
    }

    public async Task<IEnumerable<ComplianceRule>> GetActiveRulesAsync()
    {
        return await _context.ComplianceRules
            .Where(r => r.IsActive && 
                       r.EffectiveDate <= DateTime.UtcNow &&
                       (r.ExpiryDate == null || r.ExpiryDate > DateTime.UtcNow))
            .OrderBy(r => r.Framework)
            .ThenBy(r => r.Severity)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceRule>> GetRulesByFrameworkAsync(RegulatoryFramework framework)
    {
        return await _context.ComplianceRules
            .Where(r => r.Framework == framework && r.IsActive)
            .OrderBy(r => r.Severity)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceRule>> GetRulesBySeverityAsync(RuleSeverity severity)
    {
        return await _context.ComplianceRules
            .Where(r => r.Severity == severity && r.IsActive)
            .OrderBy(r => r.Framework)
            .ToListAsync();
    }

    public async Task<ComplianceRule> AddAsync(ComplianceRule rule)
    {
        rule.Id = Guid.NewGuid();
        rule.CreatedAt = DateTime.UtcNow;
        await _context.ComplianceRules.AddAsync(rule);
        await _context.SaveChangesAsync();
        return rule;
    }

    public async Task UpdateAsync(ComplianceRule rule)
    {
        rule.UpdatedAt = DateTime.UtcNow;
        _context.ComplianceRules.Update(rule);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var rule = await _context.ComplianceRules.FindAsync(id);
        if (rule != null)
        {
            _context.ComplianceRules.Remove(rule);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(string ruleCode)
    {
        return await _context.ComplianceRules
            .AnyAsync(r => r.RuleCode == ruleCode);
    }
}
