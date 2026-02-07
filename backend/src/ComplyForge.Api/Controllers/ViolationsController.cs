using ComplyForge.Application.Commands;
using ComplyForge.Application.DTOs;
using ComplyForge.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComplyForge.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ViolationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ViolationsController> _logger;

    public ViolationsController(IMediator mediator, ILogger<ViolationsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get violations dashboard with statistics
    /// </summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(ViolationsDashboardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ViolationsDashboardDto>> GetDashboard(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var query = new GetViolationsDashboardQuery 
        { 
            StartDate = startDate,
            EndDate = endDate
        };
        var dashboard = await _mediator.Send(query);
        return Ok(dashboard);
    }

    /// <summary>
    /// Resolve a compliance violation
    /// </summary>
    [HttpPut("{id}/resolve")]
    [Authorize(Policy = "ComplianceOfficer")]
    [ProducesResponseType(typeof(ComplianceViolationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComplianceViolationDto>> ResolveViolation(
        Guid id,
        [FromBody] ResolveViolationDto resolution)
    {
        var userName = User.Identity?.Name ?? "System";
        resolution.ResolvedBy = userName;

        var command = new ResolveViolationCommand
        {
            ViolationId = id,
            Resolution = resolution
        };

        try
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
