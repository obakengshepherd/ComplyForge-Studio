using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComplyForge.Infrastructure.Repositories;

public class RegulatoryReportRepository : IRegulatoryReportRepository
{
    private readonly ComplyForgeDbContext _context;

    public RegulatoryReportRepository(ComplyForgeDbContext context)
    {
        _context = context;
    }

    public async Task<RegulatoryReport?> GetByIdAsync(Guid id)
    {
        return await _context.RegulatoryReports
            .Include(r => r.Sections)
            .Include(r => r.AuditTrail)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<RegulatoryReport>> GetByFrameworkAsync(RegulatoryFramework framework)
    {
        return await _context.RegulatoryReports
            .Where(r => r.Framework == framework)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<RegulatoryReport>> GetByStatusAsync(ReportStatus status)
    {
        return await _context.RegulatoryReports
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<RegulatoryReport>> GetByPeriodAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.RegulatoryReports
            .Where(r => r.PeriodStartDate >= startDate && r.PeriodEndDate <= endDate)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync();
    }

    public async Task<RegulatoryReport> AddAsync(RegulatoryReport report)
    {
        report.Id = Guid.NewGuid();
        await _context.RegulatoryReports.AddAsync(report);
        await _context.SaveChangesAsync();
        return report;
    }

    public async Task UpdateAsync(RegulatoryReport report)
    {
        _context.RegulatoryReports.Update(report);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsForPeriodAsync(string reportCode, DateTime startDate, DateTime endDate)
    {
        return await _context.RegulatoryReports
            .AnyAsync(r => r.ReportCode == reportCode && 
                          r.PeriodStartDate == startDate && 
                          r.PeriodEndDate == endDate);
    }
}
