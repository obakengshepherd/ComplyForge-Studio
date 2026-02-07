using ComplyForge.Application.DTOs;
using ComplyForge.Domain.Interfaces;
using MediatR;

namespace ComplyForge.Application.Commands;

public class ResolveViolationCommand : IRequest<ComplianceViolationDto>
{
    public Guid ViolationId { get; set; }
    public ResolveViolationDto Resolution { get; set; } = null!;
}

public class ResolveViolationCommandHandler : IRequestHandler<ResolveViolationCommand, ComplianceViolationDto>
{
    private readonly IComplianceViolationRepository _repository;

    public ResolveViolationCommandHandler(IComplianceViolationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ComplianceViolationDto> Handle(ResolveViolationCommand request, CancellationToken cancellationToken)
    {
        var violation = await _repository.GetByIdAsync(request.ViolationId);
        if (violation == null)
        {
            throw new InvalidOperationException($"Violation with ID {request.ViolationId} not found");
        }

        violation.Status = request.Resolution.NewStatus;
        violation.ResolutionNotes = request.Resolution.ResolutionNotes;
        violation.ResolvedBy = request.Resolution.ResolvedBy;
        violation.ResolvedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(violation);

        return new ComplianceViolationDto
        {
            Id = violation.Id,
            RuleId = violation.RuleId,
            RuleCode = violation.Rule.RuleCode,
            RuleName = violation.Rule.RuleName,
            EntityId = violation.EntityId,
            EntityType = violation.EntityType,
            Status = violation.Status.ToString(),
            ViolationDetails = violation.ViolationDetails,
            Severity = violation.Severity.ToString(),
            DetectedAt = violation.DetectedAt,
            DetectedBy = violation.DetectedBy,
            ResolvedAt = violation.ResolvedAt,
            ResolvedBy = violation.ResolvedBy,
            ResolutionNotes = violation.ResolutionNotes,
            RequiresRegulatorNotification = violation.RequiresRegulatorNotification
        };
    }
}
