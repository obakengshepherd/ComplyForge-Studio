using ComplyForge.Application.Commands;
using ComplyForge.Application.DTOs;
using ComplyForge.Application.Queries;
using ComplyForge.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ComplyForge.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ComplianceRulesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ComplianceRulesController> _logger;

    public ComplianceRulesController(IMediator mediator, ILogger<ComplianceRulesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all compliance rules
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ComplianceRuleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ComplianceRuleDto>>> GetRules(
        [FromQuery] RegulatoryFramework? framework = null)
    {
        var query = new GetComplianceRulesQuery { Framework = framework };
        var rules = await _mediator.Send(query);
        return Ok(rules);
    }

    /// <summary>
    /// Create a new compliance rule
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "ComplianceOfficer")]
    [ProducesResponseType(typeof(ComplianceRuleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ComplianceRuleDto>> CreateRule(
        [FromBody] CreateComplianceRuleDto ruleDto)
    {
        var userName = User.Identity?.Name ?? "System";
        var command = new CreateComplianceRuleCommand 
        { 
            RuleDto = ruleDto,
            CreatedBy = userName
        };

        try
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetRules), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get compliance rules by framework
    /// </summary>
    [HttpGet("framework/{framework}")]
    [ProducesResponseType(typeof(List<ComplianceRuleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ComplianceRuleDto>>> GetRulesByFramework(
        RegulatoryFramework framework)
    {
        var query = new GetComplianceRulesQuery { Framework = framework };
        var rules = await _mediator.Send(query);
        return Ok(rules);
    }
}
