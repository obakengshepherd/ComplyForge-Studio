namespace ComplyForge.Domain.Entities;

/// <summary>
/// Represents a regulatory reporting entity
/// </summary>
public class RegulatoryReport
{
    public Guid Id { get; set; }
    public string ReportCode { get; set; } = string.Empty;
    public string ReportName { get; set; } = string.Empty;
    public RegulatoryFramework Framework { get; set; }
    public ReportingPeriod Period { get; set; }
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }
    public ReportStatus Status { get; set; }
    public string GeneratedBy { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? SubmittedBy { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public string ReportDataJson { get; set; } = string.Empty;
    public string? FileStoragePath { get; set; }
    public string? FileHash { get; set; } // For integrity verification
    public bool IsAutomated { get; set; }
    
    public ICollection<ReportSection> Sections { get; set; } = new List<ReportSection>();
    public ICollection<AuditTrailEntry> AuditTrail { get; set; } = new List<AuditTrailEntry>();
}

/// <summary>
/// Represents a section within a regulatory report
/// </summary>
public class ReportSection
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public int SectionOrder { get; set; }
    public string SectionDataJson { get; set; } = string.Empty;
    public bool IsCompliant { get; set; }
    public string? NonComplianceNotes { get; set; }
}
