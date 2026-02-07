using System.Text.Json;
using ComplyForge.Application.DTOs;
using ComplyForge.Domain.Entities;
using ComplyForge.Infrastructure.Services;
using MediatR;

namespace ComplyForge.Application.Commands;

public class GenerateReportCommand : IRequest<RegulatoryReportDto>
{
    public GenerateReportDto ReportRequest { get; set; } = null!;
}

public class GenerateReportCommandHandler : IRequestHandler<GenerateReportCommand, RegulatoryReportDto>
{
    private readonly IReportGenerationService _reportService;

    public GenerateReportCommandHandler(IReportGenerationService reportService)
    {
        _reportService = reportService;
    }

    public async Task<RegulatoryReportDto> Handle(GenerateReportCommand request, CancellationToken cancellationToken)
    {
        var report = request.ReportRequest.Framework switch
        {
            RegulatoryFramework.FICA => await _reportService.GenerateFICAReportAsync(
                request.ReportRequest.PeriodStartDate,
                request.ReportRequest.PeriodEndDate,
                request.ReportRequest.GeneratedBy),
            
            RegulatoryFramework.POPIA => await _reportService.GeneratePOPIAReportAsync(
                request.ReportRequest.PeriodStartDate,
                request.ReportRequest.PeriodEndDate,
                request.ReportRequest.GeneratedBy),
            
            RegulatoryFramework.SARB => await _reportService.GenerateSARBReportAsync(
                request.ReportRequest.PeriodStartDate,
                request.ReportRequest.PeriodEndDate,
                request.ReportRequest.GeneratedBy),
            
            _ => throw new NotSupportedException($"Report generation for {request.ReportRequest.Framework} is not supported")
        };

        return new RegulatoryReportDto
        {
            Id = report.Id,
            ReportCode = report.ReportCode,
            ReportName = report.ReportName,
            Framework = report.Framework.ToString(),
            Period = report.Period.ToString(),
            PeriodStartDate = report.PeriodStartDate,
            PeriodEndDate = report.PeriodEndDate,
            Status = report.Status.ToString(),
            GeneratedBy = report.GeneratedBy,
            GeneratedAt = report.GeneratedAt,
            IsAutomated = report.IsAutomated,
            Sections = report.Sections.Select(s => new ReportSectionDto
            {
                Id = s.Id,
                SectionName = s.SectionName,
                SectionOrder = s.SectionOrder,
                IsCompliant = s.IsCompliant,
                NonComplianceNotes = s.NonComplianceNotes,
                SectionData = JsonSerializer.Deserialize<object>(s.SectionDataJson)
            }).ToList()
        };
    }
}
