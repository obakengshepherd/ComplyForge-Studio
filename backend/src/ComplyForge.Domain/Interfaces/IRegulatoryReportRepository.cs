namespace ComplyForge.Domain.Interfaces;

using ComplyForge.Domain.Entities;

/// <summary>
/// Repository interface for RegulatoryReport entities
/// </summary>
public interface IRegulatoryReportRepository
{
    Task<RegulatoryReport?> GetByIdAsync(Guid id);
    Task<IEnumerable<RegulatoryReport>> GetByFrameworkAsync(RegulatoryFramework framework);
    Task<IEnumerable<RegulatoryReport>> GetByStatusAsync(ReportStatus status);
    Task<IEnumerable<RegulatoryReport>> GetByPeriodAsync(DateTime startDate, DateTime endDate);
    Task<RegulatoryReport> AddAsync(RegulatoryReport report);
    Task UpdateAsync(RegulatoryReport report);
    Task<bool> ExistsForPeriodAsync(string reportCode, DateTime startDate, DateTime endDate);
}
