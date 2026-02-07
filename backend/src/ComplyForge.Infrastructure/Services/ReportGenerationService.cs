using System.Text.Json;
using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ComplyForge.Infrastructure.Services;

public interface IReportGenerationService
{
    Task<RegulatoryReport> GenerateFICAReportAsync(DateTime startDate, DateTime endDate, string generatedBy);
    Task<RegulatoryReport> GeneratePOPIAReportAsync(DateTime startDate, DateTime endDate, string generatedBy);
    Task<RegulatoryReport> GenerateSARBReportAsync(DateTime startDate, DateTime endDate, string generatedBy);
}

public class ReportGenerationService : IReportGenerationService
{
    private readonly IRegulatoryReportRepository _reportRepository;
    private readonly IComplianceViolationRepository _violationRepository;
    private readonly IComplianceRuleRepository _ruleRepository;
    private readonly ILogger<ReportGenerationService> _logger;

    public ReportGenerationService(
        IRegulatoryReportRepository reportRepository,
        IComplianceViolationRepository violationRepository,
        IComplianceRuleRepository ruleRepository,
        ILogger<ReportGenerationService> logger)
    {
        _reportRepository = reportRepository;
        _violationRepository = violationRepository;
        _ruleRepository = ruleRepository;
        _logger = logger;
    }

    public async Task<RegulatoryReport> GenerateFICAReportAsync(
        DateTime startDate, 
        DateTime endDate, 
        string generatedBy)
    {
        _logger.LogInformation("Generating FICA report for period {StartDate} to {EndDate}", startDate, endDate);

        var report = new RegulatoryReport
        {
            Id = Guid.NewGuid(),
            ReportCode = $"FICA-{startDate:yyyyMM}",
            ReportName = $"FICA Compliance Report - {startDate:MMMM yyyy}",
            Framework = RegulatoryFramework.FICA,
            Period = ReportingPeriod.Monthly,
            PeriodStartDate = startDate,
            PeriodEndDate = endDate,
            Status = ReportStatus.Generating,
            GeneratedBy = generatedBy,
            GeneratedAt = DateTime.UtcNow,
            IsAutomated = true
        };

        // Get all FICA violations in period
        var violations = await _violationRepository.GetViolationsByDateRangeAsync(startDate, endDate);
        var ficaViolations = violations.Where(v => v.Rule.Framework == RegulatoryFramework.FICA).ToList();

        // Section 1: Executive Summary
        var executiveSummary = new ReportSection
        {
            Id = Guid.NewGuid(),
            ReportId = report.Id,
            SectionName = "Executive Summary",
            SectionOrder = 1,
            SectionDataJson = JsonSerializer.Serialize(new
            {
                TotalViolations = ficaViolations.Count,
                CriticalViolations = ficaViolations.Count(v => v.Severity == RuleSeverity.Critical),
                HighViolations = ficaViolations.Count(v => v.Severity == RuleSeverity.High),
                ResolvedViolations = ficaViolations.Count(v => v.Status == ViolationStatus.Remediated),
                PendingViolations = ficaViolations.Count(v => v.Status != ViolationStatus.Remediated && v.Status != ViolationStatus.Closed)
            }),
            IsCompliant = ficaViolations.Count(v => v.Severity == RuleSeverity.Critical && v.Status != ViolationStatus.Remediated) == 0
        };

        // Section 2: KYC Compliance
        var kycViolations = ficaViolations.Where(v => v.Rule.RuleCode.Contains("KYC")).ToList();
        var kycSection = new ReportSection
        {
            Id = Guid.NewGuid(),
            ReportId = report.Id,
            SectionName = "Know Your Customer (KYC) Compliance",
            SectionOrder = 2,
            SectionDataJson = JsonSerializer.Serialize(new
            {
                TotalKYCViolations = kycViolations.Count,
                IdentityVerificationIssues = kycViolations.Count(v => v.Rule.RuleCode == "FICA-KYC-001"),
                ViolationsByStatus = kycViolations.GroupBy(v => v.Status)
                    .ToDictionary(g => g.Key.ToString(), g => g.Count())
            }),
            IsCompliant = kycViolations.Count(v => v.Severity == RuleSeverity.Critical) == 0
        };

        // Section 3: Transaction Monitoring
        var txnViolations = ficaViolations.Where(v => v.Rule.RuleCode.Contains("TXN")).ToList();
        var txnSection = new ReportSection
        {
            Id = Guid.NewGuid(),
            ReportId = report.Id,
            SectionName = "Transaction Monitoring",
            SectionOrder = 3,
            SectionDataJson = JsonSerializer.Serialize(new
            {
                TotalTransactionViolations = txnViolations.Count,
                HighValueTransactions = txnViolations.Count(v => v.Rule.RuleCode == "FICA-TXN-001"),
                SuspiciousActivityDetected = txnViolations.Count(v => v.RequiresRegulatorNotification)
            }),
            IsCompliant = txnViolations.Count(v => v.RequiresRegulatorNotification && v.NotifiedAt == null) == 0
        };

        report.Sections = new List<ReportSection> { executiveSummary, kycSection, txnSection };
        report.ReportDataJson = JsonSerializer.Serialize(new
        {
            GeneratedAt = report.GeneratedAt,
            Period = new { startDate, endDate },
            TotalSections = report.Sections.Count,
            OverallCompliance = report.Sections.All(s => s.IsCompliant)
        });

        report.Status = ReportStatus.Draft;
        await _reportRepository.AddAsync(report);

        _logger.LogInformation("FICA report generated successfully with ID {ReportId}", report.Id);
        return report;
    }

    public async Task<RegulatoryReport> GeneratePOPIAReportAsync(
        DateTime startDate, 
        DateTime endDate, 
        string generatedBy)
    {
        _logger.LogInformation("Generating POPIA report for period {StartDate} to {EndDate}", startDate, endDate);

        var report = new RegulatoryReport
        {
            Id = Guid.NewGuid(),
            ReportCode = $"POPIA-{startDate:yyyyMM}",
            ReportName = $"POPIA Compliance Report - {startDate:MMMM yyyy}",
            Framework = RegulatoryFramework.POPIA,
            Period = ReportingPeriod.Monthly,
            PeriodStartDate = startDate,
            PeriodEndDate = endDate,
            Status = ReportStatus.Generating,
            GeneratedBy = generatedBy,
            GeneratedAt = DateTime.UtcNow,
            IsAutomated = true
        };

        var violations = await _violationRepository.GetViolationsByDateRangeAsync(startDate, endDate);
        var popiaViolations = violations.Where(v => v.Rule.Framework == RegulatoryFramework.POPIA).ToList();

        // Section 1: Data Protection Overview
        var overviewSection = new ReportSection
        {
            Id = Guid.NewGuid(),
            ReportId = report.Id,
            SectionName = "Data Protection Overview",
            SectionOrder = 1,
            SectionDataJson = JsonSerializer.Serialize(new
            {
                TotalViolations = popiaViolations.Count,
                ConsentViolations = popiaViolations.Count(v => v.Rule.RuleCode.Contains("CON")),
                DataBreaches = popiaViolations.Count(v => v.Severity == RuleSeverity.Critical),
                RemediationRate = popiaViolations.Count > 0 
                    ? (double)popiaViolations.Count(v => v.Status == ViolationStatus.Remediated) / popiaViolations.Count * 100 
                    : 100.0
            }),
            IsCompliant = popiaViolations.Count(v => v.Severity == RuleSeverity.Critical && v.Status != ViolationStatus.Remediated) == 0
        };

        report.Sections = new List<ReportSection> { overviewSection };
        report.ReportDataJson = JsonSerializer.Serialize(new
        {
            GeneratedAt = report.GeneratedAt,
            Period = new { startDate, endDate },
            ComplianceStatus = overviewSection.IsCompliant ? "Compliant" : "Non-Compliant"
        });

        report.Status = ReportStatus.Draft;
        await _reportRepository.AddAsync(report);

        return report;
    }

    public async Task<RegulatoryReport> GenerateSARBReportAsync(
        DateTime startDate, 
        DateTime endDate, 
        string generatedBy)
    {
        _logger.LogInformation("Generating SARB report for period {StartDate} to {EndDate}", startDate, endDate);

        var report = new RegulatoryReport
        {
            Id = Guid.NewGuid(),
            ReportCode = $"SARB-{startDate:yyyyMM}",
            ReportName = $"SARB Regulatory Report - {startDate:MMMM yyyy}",
            Framework = RegulatoryFramework.SARB,
            Period = ReportingPeriod.Monthly,
            PeriodStartDate = startDate,
            PeriodEndDate = endDate,
            Status = ReportStatus.Generating,
            GeneratedBy = generatedBy,
            GeneratedAt = DateTime.UtcNow,
            IsAutomated = true
        };

        // SARB-specific report generation logic
        var sectionData = new ReportSection
        {
            Id = Guid.NewGuid(),
            ReportId = report.Id,
            SectionName = "Reserve Bank Compliance",
            SectionOrder = 1,
            SectionDataJson = JsonSerializer.Serialize(new
            {
                ReportingPeriod = $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}",
                ComplianceStatus = "Under Review"
            }),
            IsCompliant = true
        };

        report.Sections = new List<ReportSection> { sectionData };
        report.Status = ReportStatus.Draft;
        await _reportRepository.AddAsync(report);

        return report;
    }
}
