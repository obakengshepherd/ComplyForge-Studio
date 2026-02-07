using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComplyForge.Infrastructure.Repositories;

public class ComplianceViolationRepository : IComplianceViolationRepository
{
    private readonly ComplyForgeDbContext _context;

    public ComplianceViolationRepository(ComplyForgeDbContext context)
    {
        _context = context;
    }

    public async Task<ComplianceViolation?> GetByIdAsync(Guid id)
    {
        return await _context.ComplianceViolations
            .Include(v => v.Rule)
            .Include(v => v.WorkflowSteps)
            .Include(v => v.AuditTrail)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<IEnumerable<ComplianceViolation>> GetByRuleIdAsync(Guid ruleId)
    {
        return await _context.ComplianceViolations
            .Include(v => v.Rule)
            .Where(v => v.RuleId == ruleId)
            .OrderByDescending(v => v.DetectedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceViolation>> GetByStatusAsync(ViolationStatus status)
    {
        return await _context.ComplianceViolations
            .Include(v => v.Rule)
            .Where(v => v.Status == status)
            .OrderByDescending(v => v.DetectedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceViolation>> GetOpenViolationsAsync()
    {
        var openStatuses = new[] 
        { 
            ViolationStatus.Detected, 
            ViolationStatus.UnderReview, 
            ViolationStatus.Confirmed,
            ViolationStatus.Escalated 
        };

        return await _context.ComplianceViolations
            .Include(v => v.Rule)
            .Where(v => openStatuses.Contains(v.Status))
            .OrderByDescending(v => v.Severity)
            .ThenByDescending(v => v.DetectedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ComplianceViolation>> GetViolationsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.ComplianceViolations
            .Include(v => v.Rule)
            .Where(v => v.DetectedAt >= startDate && v.DetectedAt <= endDate)
            .OrderByDescending(v => v.DetectedAt)
            .ToListAsync();
    }

    public async Task<ComplianceViolation> AddAsync(ComplianceViolation violation)
    {
        violation.Id = Guid.NewGuid();
        await _context.ComplianceViolations.AddAsync(violation);
        await _context.SaveChangesAsync();
        return violation;
    }

    public async Task UpdateAsync(ComplianceViolation violation)
    {
        _context.ComplianceViolations.Update(violation);
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetViolationCountByFrameworkAsync(RegulatoryFramework framework)
    {
        return await _context.ComplianceViolations
            .Include(v => v.Rule)
            .Where(v => v.Rule.Framework == framework)
            .CountAsync();
    }

    public async Task<Dictionary<RuleSeverity, int>> GetViolationCountsBySeverityAsync()
    {
        return await _context.ComplianceViolations
            .GroupBy(v => v.Severity)
            .Select(g => new { Severity = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Severity, x => x.Count);
    }
}
