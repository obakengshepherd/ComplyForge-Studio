using ComplyForge.Application.DTOs;
using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using MediatR;

namespace ComplyForge.Application.Queries;

public class GetComplianceRulesQuery : IRequest<List<ComplianceRuleDto>>
{
    public RegulatoryFramework? Framework { get; set; }
    public bool? ActiveOnly { get; set; } = true;
}

public class GetComplianceRulesQueryHandler : IRequestHandler<GetComplianceRulesQuery, List<ComplianceRuleDto>>
{
    private readonly IComplianceRuleRepository _repository;

    public GetComplianceRulesQueryHandler(IComplianceRuleRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ComplianceRuleDto>> Handle(GetComplianceRulesQuery request, CancellationToken cancellationToken)
    {
        var rules = request.Framework.HasValue
            ? await _repository.GetRulesByFrameworkAsync(request.Framework.Value)
            : await _repository.GetActiveRulesAsync();

        return rules.Select(r => new ComplianceRuleDto
        {
            Id = r.Id,
            RuleCode = r.RuleCode,
            RuleName = r.RuleName,
            Description = r.Description,
            Framework = r.Framework.ToString(),
            Severity = r.Severity.ToString(),
            RuleExpression = r.RuleExpression,
            IsActive = r.IsActive,
            EffectiveDate = r.EffectiveDate,
            ExpiryDate = r.ExpiryDate,
            CreatedBy = r.CreatedBy,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        }).ToList();
    }
}
