using ComplyForge.Application.DTOs;
using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using MediatR;

namespace ComplyForge.Application.Commands;

public class CreateComplianceRuleCommand : IRequest<ComplianceRuleDto>
{
    public CreateComplianceRuleDto RuleDto { get; set; } = null!;
    public string CreatedBy { get; set; } = string.Empty;
}

public class CreateComplianceRuleCommandHandler : IRequestHandler<CreateComplianceRuleCommand, ComplianceRuleDto>
{
    private readonly IComplianceRuleRepository _repository;

    public CreateComplianceRuleCommandHandler(IComplianceRuleRepository repository)
    {
        _repository = repository;
    }

    public async Task<ComplianceRuleDto> Handle(CreateComplianceRuleCommand request, CancellationToken cancellationToken)
    {
        // Check if rule code already exists
        if (await _repository.ExistsAsync(request.RuleDto.RuleCode))
        {
            throw new InvalidOperationException($"Rule with code {request.RuleDto.RuleCode} already exists");
        }

        var rule = new ComplianceRule
        {
            Id = Guid.NewGuid(),
            RuleCode = request.RuleDto.RuleCode,
            RuleName = request.RuleDto.RuleName,
            Description = request.RuleDto.Description,
            Framework = request.RuleDto.Framework,
            Severity = request.RuleDto.Severity,
            RuleExpression = request.RuleDto.RuleExpression,
            IsActive = true,
            EffectiveDate = request.RuleDto.EffectiveDate,
            ExpiryDate = request.RuleDto.ExpiryDate,
            CreatedBy = request.CreatedBy,
            CreatedAt = DateTime.UtcNow
        };

        var createdRule = await _repository.AddAsync(rule);

        return new ComplianceRuleDto
        {
            Id = createdRule.Id,
            RuleCode = createdRule.RuleCode,
            RuleName = createdRule.RuleName,
            Description = createdRule.Description,
            Framework = createdRule.Framework.ToString(),
            Severity = createdRule.Severity.ToString(),
            RuleExpression = createdRule.RuleExpression,
            IsActive = createdRule.IsActive,
            EffectiveDate = createdRule.EffectiveDate,
            ExpiryDate = createdRule.ExpiryDate,
            CreatedBy = createdRule.CreatedBy,
            CreatedAt = createdRule.CreatedAt
        };
    }
}
