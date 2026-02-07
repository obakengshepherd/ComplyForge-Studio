using ComplyForge.Application.DTOs;
using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using MediatR;

namespace ComplyForge.Application.Queries;

public class GetViolationsDashboardQuery : IRequest<ViolationsDashboardDto>
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class GetViolationsDashboardQueryHandler : IRequestHandler<GetViolationsDashboardQuery, ViolationsDashboardDto>
{
    private readonly IComplianceViolationRepository _violationRepository;

    public GetViolationsDashboardQueryHandler(IComplianceViolationRepository violationRepository)
    {
        _violationRepository = violationRepository;
    }

    public async Task<ViolationsDashboardDto> Handle(GetViolationsDashboardQuery request, CancellationToken cancellationToken)
    {
        var startDate = request.StartDate ?? DateTime.UtcNow.AddMonths(-1);
        var endDate = request.EndDate ?? DateTime.UtcNow;

        var violations = await _violationRepository.GetViolationsByDateRangeAsync(startDate, endDate);
        var violationsList = violations.ToList();

        var dashboard = new ViolationsDashboardDto
        {
            TotalViolations = violationsList.Count,
            OpenViolations = violationsList.Count(v => v.Status != ViolationStatus.Closed && v.Status != ViolationStatus.Remediated),
            CriticalViolations = violationsList.Count(v => v.Severity == RuleSeverity.Critical),
            ResolvedViolations = violationsList.Count(v => v.Status == ViolationStatus.Remediated),
            ViolationsByFramework = violationsList
                .GroupBy(v => v.Rule.Framework.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            ViolationsBySeverity = violationsList
                .GroupBy(v => v.Severity.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            ViolationsByStatus = violationsList
                .GroupBy(v => v.Status.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            RecentViolations = violationsList
                .OrderByDescending(v => v.DetectedAt)
                .Take(10)
                .Select(v => new RecentViolationDto
                {
                    Id = v.Id,
                    RuleCode = v.Rule.RuleCode,
                    RuleName = v.Rule.RuleName,
                    Severity = v.Severity.ToString(),
                    Status = v.Status.ToString(),
                    DetectedAt = v.DetectedAt
                }).ToList()
        };

        return dashboard;
    }
}
