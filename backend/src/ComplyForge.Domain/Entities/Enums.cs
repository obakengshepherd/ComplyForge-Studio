namespace ComplyForge.Domain.Entities;

/// <summary>
/// Represents the regulatory frameworks supported by ComplyForge Studio
/// </summary>
public enum RegulatoryFramework
{
    FICA,           // Financial Intelligence Centre Act
    POPIA,          // Protection of Personal Information Act
    SARB,           // South African Reserve Bank
    FAIS,           // Financial Advisory and Intermediary Services
    NCA,            // National Credit Act
    CompaniesAct,   // Companies Act
    Custom
}

/// <summary>
/// Severity levels for compliance violations
/// </summary>
public enum RuleSeverity
{
    Critical,
    High,
    Medium,
    Low,
    Informational
}

/// <summary>
/// Status of a compliance violation
/// </summary>
public enum ViolationStatus
{
    Detected,
    UnderReview,
    Confirmed,
    FalsePositive,
    Remediated,
    Escalated,
    Closed
}

/// <summary>
/// Audit actions tracking system changes
/// </summary>
public enum AuditAction
{
    Created,
    Updated,
    Deleted,
    Viewed,
    Approved,
    Rejected,
    Submitted,
    Executed,
    Escalated,
    Resolved
}

/// <summary>
/// Status of a workflow step
/// </summary>
public enum WorkflowStepStatus
{
    Pending,
    InProgress,
    Completed,
    Blocked,
    Skipped,
    Cancelled
}

/// <summary>
/// Reporting frequency
/// </summary>
public enum ReportingPeriod
{
    Daily,
    Weekly,
    Monthly,
    Quarterly,
    Annual,
    AdHoc
}

/// <summary>
/// Status of a regulatory report
/// </summary>
public enum ReportStatus
{
    Generating,
    Draft,
    PendingReview,
    Approved,
    Submitted,
    Rejected,
    Archived
}
