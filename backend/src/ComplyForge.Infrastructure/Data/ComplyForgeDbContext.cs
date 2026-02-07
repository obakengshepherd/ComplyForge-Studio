using ComplyForge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComplyForge.Infrastructure.Data;

public class ComplyForgeDbContext : DbContext
{
    public ComplyForgeDbContext(DbContextOptions<ComplyForgeDbContext> options) 
        : base(options)
    {
    }

    public DbSet<ComplianceRule> ComplianceRules { get; set; } = null!;
    public DbSet<ComplianceViolation> ComplianceViolations { get; set; } = null!;
    public DbSet<RegulatoryReport> RegulatoryReports { get; set; } = null!;
    public DbSet<ReportSection> ReportSections { get; set; } = null!;
    public DbSet<AuditTrailEntry> AuditTrailEntries { get; set; } = null!;
    public DbSet<ViolationWorkflowStep> ViolationWorkflowSteps { get; set; } = null!;
    public DbSet<RuleExecution> RuleExecutions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureComplianceRule(modelBuilder);
        ConfigureComplianceViolation(modelBuilder);
        ConfigureRegulatoryReport(modelBuilder);
        ConfigureReportSection(modelBuilder);
        ConfigureAuditTrailEntry(modelBuilder);
        ConfigureViolationWorkflowStep(modelBuilder);
        ConfigureRuleExecution(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void ConfigureComplianceRule(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceRule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.RuleCode).IsUnique();
            entity.HasIndex(e => new { e.Framework, e.IsActive });
            entity.Property(e => e.RuleCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.RuleName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.RuleExpression).HasColumnType("jsonb");
            entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        });
    }

    private static void ConfigureComplianceViolation(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceViolation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.RuleId, e.Status });
            entity.HasIndex(e => e.DetectedAt);
            entity.HasIndex(e => new { e.EntityId, e.EntityType });
            entity.Property(e => e.EntityType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ViolationDetails).HasColumnType("text");
            entity.Property(e => e.EvidenceData).HasColumnType("jsonb");
            entity.Property(e => e.DetectedBy).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ResolvedBy).HasMaxLength(100);
            
            entity.HasOne(e => e.Rule)
                .WithMany(r => r.Violations)
                .HasForeignKey(e => e.RuleId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureRegulatoryReport(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RegulatoryReport>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ReportCode);
            entity.HasIndex(e => new { e.Framework, e.Status });
            entity.HasIndex(e => new { e.PeriodStartDate, e.PeriodEndDate });
            entity.Property(e => e.ReportCode).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ReportName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.GeneratedBy).HasMaxLength(100).IsRequired();
            entity.Property(e => e.ReportDataJson).HasColumnType("jsonb");
            entity.Property(e => e.FileStoragePath).HasMaxLength(500);
            entity.Property(e => e.FileHash).HasMaxLength(128);
        });
    }

    private static void ConfigureReportSection(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReportSection>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.ReportId, e.SectionOrder });
            entity.Property(e => e.SectionName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.SectionDataJson).HasColumnType("jsonb");
        });
    }

    private static void ConfigureAuditTrailEntry(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditTrailEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.EntityType, e.EntityId });
            entity.HasIndex(e => e.PerformedAt);
            entity.HasIndex(e => e.PerformedBy);
            entity.Property(e => e.EntityType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.PerformedBy).HasMaxLength(100).IsRequired();
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.UserAgent).HasMaxLength(500);
            entity.Property(e => e.PreviousState).HasColumnType("jsonb");
            entity.Property(e => e.NewState).HasColumnType("jsonb");
            entity.Property(e => e.Metadata).HasColumnType("jsonb");
        });
    }

    private static void ConfigureViolationWorkflowStep(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ViolationWorkflowStep>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.ViolationId, e.StepOrder });
            entity.HasIndex(e => new { e.AssignedTo, e.Status });
            entity.Property(e => e.StepName).HasMaxLength(200).IsRequired();
            entity.Property(e => e.AssignedTo).HasMaxLength(100);
            entity.Property(e => e.CompletedBy).HasMaxLength(100);
            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            
            entity.HasOne(e => e.Violation)
                .WithMany(v => v.WorkflowSteps)
                .HasForeignKey(e => e.ViolationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureRuleExecution(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RuleExecution>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.RuleId, e.ExecutedAt });
            entity.Property(e => e.ExecutionContext).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ExecutionMetadataJson).HasColumnType("jsonb");
            
            entity.HasOne(e => e.Rule)
                .WithMany(r => r.Executions)
                .HasForeignKey(e => e.RuleId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed FICA compliance rules
        var ficaRule1 = new ComplianceRule
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
            RuleCode = "FICA-KYC-001",
            RuleName = "Customer Due Diligence - Identity Verification",
            Description = "All customers must have verified identity documents (ID, Passport, or Driver's License)",
            Framework = RegulatoryFramework.FICA,
            Severity = RuleSeverity.Critical,
            RuleExpression = @"{""LogicalOperator"":""OR"",""Conditions"":[]}",
            IsActive = true,
            EffectiveDate = new DateTime(2024, 1, 1),
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        var ficaRule2 = new ComplianceRule
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
            RuleCode = "FICA-TXN-001",
            RuleName = "High-Value Transaction Monitoring",
            Description = "Transactions exceeding ZAR 25,000 require enhanced scrutiny",
            Framework = RegulatoryFramework.FICA,
            Severity = RuleSeverity.High,
            RuleExpression = @"{""LogicalOperator"":""AND"",""Conditions"":[]}",
            IsActive = true,
            EffectiveDate = new DateTime(2024, 1, 1),
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        var ficaRule3 = new ComplianceRule
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
            RuleCode = "FICA-SUSP-001",
            RuleName = "Suspicious Activity Reporting",
            Description = "All suspicious transactions must be reported to FIC within 10 business days",
            Framework = RegulatoryFramework.FICA,
            Severity = RuleSeverity.Critical,
            RuleExpression = @"{""LogicalOperator"":""OR"",""Conditions"":[]}",
            IsActive = true,
            EffectiveDate = new DateTime(2024, 1, 1),
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        // Seed POPIA compliance rules
        var popiaRule1 = new ComplianceRule
        {
            Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
            RuleCode = "POPIA-CON-001",
            RuleName = "Consent Verification",
            Description = "Personal information processing requires explicit customer consent",
            Framework = RegulatoryFramework.POPIA,
            Severity = RuleSeverity.Critical,
            RuleExpression = @"{""LogicalOperator"":""OR"",""Conditions"":[]}",
            IsActive = true,
            EffectiveDate = new DateTime(2024, 1, 1),
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        var popiaRule2 = new ComplianceRule
        {
            Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
            RuleCode = "POPIA-DATA-001",
            RuleName = "Data Retention Policy",
            Description = "Personal data must be retained only for as long as necessary",
            Framework = RegulatoryFramework.POPIA,
            Severity = RuleSeverity.High,
            RuleExpression = @"{""LogicalOperator"":""AND"",""Conditions"":[]}",
            IsActive = true,
            EffectiveDate = new DateTime(2024, 1, 1),
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        // Seed SARB compliance rules
        var sarbRule1 = new ComplianceRule
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000001"),
            RuleCode = "SARB-PROM-001",
            RuleName = "Prudential Requirements Monitoring",
            Description = "Monitor compliance with Reserve Bank prudential requirements",
            Framework = RegulatoryFramework.SARB,
            Severity = RuleSeverity.High,
            RuleExpression = @"{""LogicalOperator"":""AND"",""Conditions"":[]}",
            IsActive = true,
            EffectiveDate = new DateTime(2024, 1, 1),
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        modelBuilder.Entity<ComplianceRule>().HasData(ficaRule1, ficaRule2, ficaRule3, popiaRule1, popiaRule2, sarbRule1);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.Entity is ComplianceRule rule)
            {
                if (entry.State == EntityState.Added)
                {
                    rule.CreatedAt = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    rule.UpdatedAt = DateTime.UtcNow;
                }
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
