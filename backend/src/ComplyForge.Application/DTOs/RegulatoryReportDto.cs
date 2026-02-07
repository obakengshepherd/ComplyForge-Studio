using ComplyForge.Domain.Entities;

namespace ComplyForge.Application.DTOs;

public class RegulatoryReportDto
{
    public Guid Id { get; set; }
    public string ReportCode { get; set; } = string.Empty;
    public string ReportName { get; set; } = string.Empty;
    public string Framework { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string GeneratedBy { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public bool IsAutomated { get; set; }
    public List<ReportSectionDto>? Sections { get; set; }
}

public class ReportSectionDto
{
    public Guid Id { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public int SectionOrder { get; set; }
    public bool IsCompliant { get; set; }
    public string? NonComplianceNotes { get; set; }
    public object? SectionData { get; set; }
}

public class GenerateReportDto
{
    public RegulatoryFramework Framework { get; set; }
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }
    public string GeneratedBy { get; set; } = string.Empty;
}

public class ApproveReportDto
{
    public string ReviewedBy { get; set; } = string.Empty;
    public string? Comments { get; set; }
}
