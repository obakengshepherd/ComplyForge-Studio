using ComplyForge.Application.Commands;
using ComplyForge.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComplyForge.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IMediator mediator, ILogger<ReportsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Generate a new regulatory report
    /// </summary>
    [HttpPost("generate")]
    [Authorize(Policy = "ComplianceOfficer")]
    [ProducesResponseType(typeof(RegulatoryReportDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RegulatoryReportDto>> GenerateReport(
        [FromBody] GenerateReportDto reportRequest)
    {
        var userName = User.Identity?.Name ?? "System";
        reportRequest.GeneratedBy = userName;

        var command = new GenerateReportCommand { ReportRequest = reportRequest };

        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GenerateReport), new { id = result.Id }, result);
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
