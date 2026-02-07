using System.Text.Json;
using ComplyForge.Domain.Entities;
using ComplyForge.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ComplyForge.Infrastructure.RulesEngine;

/// <summary>
/// Result of evaluating a single rule
/// </summary>
public class RuleEvaluationResult
{
    public Guid RuleId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public bool IsViolation { get; set; }
    public RuleSeverity Severity { get; set; }
    public string? ViolationDetails { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime EvaluatedAt { get; set; }
}

/// <summary>
/// Result of batch evaluation of rules
/// </summary>
public class BatchEvaluationResult
{
    public int TotalEntitiesEvaluated { get; set; }
    public int TotalRulesExecuted { get; set; }
    public int TotalViolations { get; set; }
    public TimeSpan ExecutionDuration { get; set; }
    public IEnumerable<RuleEvaluationResult> Results { get; set; } = new List<RuleEvaluationResult>();
    public DateTime EvaluatedAt { get; set; }
}

/// <summary>
/// Rule logic definition
/// </summary>
public class RuleLogic
{
    public string LogicalOperator { get; set; } = "AND";
    public List<RuleCondition> Conditions { get; set; } = new();
}

/// <summary>
/// Single rule condition
/// </summary>
public class RuleCondition
{
    public string Field { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty;
    public object Value { get; set; } = null!;
}

public interface IComplianceRuleEngine
{
    Task<RuleEvaluationResult> EvaluateRuleAsync<TEntity>(ComplianceRule rule, TEntity entity);
    Task<IEnumerable<RuleEvaluationResult>> EvaluateAllRulesAsync<TEntity>(TEntity entity, RegulatoryFramework? framework = null);
    Task<BatchEvaluationResult> EvaluateBatchAsync<TEntity>(IEnumerable<TEntity> entities, RegulatoryFramework? framework = null);
}

public class ComplianceRuleEngine : IComplianceRuleEngine
{
    private readonly IComplianceRuleRepository _ruleRepository;
    private readonly ILogger<ComplianceRuleEngine> _logger;
    private readonly Dictionary<string, Func<object, object, bool>> _operators;

    public ComplianceRuleEngine(
        IComplianceRuleRepository ruleRepository,
        ILogger<ComplianceRuleEngine> logger)
    {
        _ruleRepository = ruleRepository;
        _logger = logger;
        _operators = InitializeOperators();
    }

    public async Task<RuleEvaluationResult> EvaluateRuleAsync<TEntity>(ComplianceRule rule, TEntity entity)
    {
        var result = new RuleEvaluationResult
        {
            RuleId = rule.Id,
            RuleCode = rule.RuleCode,
            EntityType = typeof(TEntity).Name,
            EvaluatedAt = DateTime.UtcNow
        };

        try
        {
            var ruleLogic = JsonSerializer.Deserialize<RuleLogic>(rule.RuleExpression);
            if (ruleLogic == null)
            {
                result.IsViolation = false;
                result.ErrorMessage = "Invalid rule expression";
                return result;
            }

            result.IsViolation = EvaluateConditions(ruleLogic, entity);
            
            if (result.IsViolation)
            {
                result.ViolationDetails = GenerateViolationDetails(rule, entity, ruleLogic);
                result.Severity = rule.Severity;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error evaluating rule {RuleCode}", rule.RuleCode);
            result.IsViolation = false;
            result.ErrorMessage = ex.Message;
        }

        return result;
    }

    public async Task<IEnumerable<RuleEvaluationResult>> EvaluateAllRulesAsync<TEntity>(
        TEntity entity, 
        RegulatoryFramework? framework = null)
    {
        var rules = framework.HasValue
            ? await _ruleRepository.GetRulesByFrameworkAsync(framework.Value)
            : await _ruleRepository.GetActiveRulesAsync();

        var results = new List<RuleEvaluationResult>();
        
        foreach (var rule in rules)
        {
            var result = await EvaluateRuleAsync(rule, entity);
            results.Add(result);
        }

        return results;
    }

    public async Task<BatchEvaluationResult> EvaluateBatchAsync<TEntity>(
        IEnumerable<TEntity> entities, 
        RegulatoryFramework? framework = null)
    {
        var startTime = DateTime.UtcNow;
        var allResults = new List<RuleEvaluationResult>();
        var entityList = entities.ToList();

        foreach (var entity in entityList)
        {
            var entityResults = await EvaluateAllRulesAsync(entity, framework);
            allResults.AddRange(entityResults);
        }

        var endTime = DateTime.UtcNow;

        return new BatchEvaluationResult
        {
            TotalEntitiesEvaluated = entityList.Count,
            TotalRulesExecuted = allResults.Count,
            TotalViolations = allResults.Count(r => r.IsViolation),
            ExecutionDuration = endTime - startTime,
            Results = allResults,
            EvaluatedAt = startTime
        };
    }

    private bool EvaluateConditions<TEntity>(RuleLogic logic, TEntity entity)
    {
        if (logic.Conditions == null || !logic.Conditions.Any())
            return false;

        var results = logic.Conditions.Select(condition => EvaluateCondition(condition, entity)).ToList();

        return logic.LogicalOperator switch
        {
            "AND" => results.All(r => r),
            "OR" => results.Any(r => r),
            "NOT" => !results.FirstOrDefault(),
            _ => false
        };
    }

    private bool EvaluateCondition<TEntity>(RuleCondition condition, TEntity entity)
    {
        var property = typeof(TEntity).GetProperty(condition.Field);
        if (property == null) return false;

        var actualValue = property.GetValue(entity);
        
        if (!_operators.TryGetValue(condition.Operator, out var operatorFunc))
            return false;

        return operatorFunc(actualValue!, condition.Value);
    }

    private Dictionary<string, Func<object, object, bool>> InitializeOperators()
    {
        return new Dictionary<string, Func<object, object, bool>>
        {
            ["equals"] = (a, b) => Equals(a, b),
            ["notEquals"] = (a, b) => !Equals(a, b),
            ["greaterThan"] = (a, b) => Convert.ToDecimal(a) > Convert.ToDecimal(b),
            ["lessThan"] = (a, b) => Convert.ToDecimal(a) < Convert.ToDecimal(b),
            ["greaterThanOrEqual"] = (a, b) => Convert.ToDecimal(a) >= Convert.ToDecimal(b),
            ["lessThanOrEqual"] = (a, b) => Convert.ToDecimal(a) <= Convert.ToDecimal(b),
            ["contains"] = (a, b) => a?.ToString()?.Contains(b?.ToString() ?? "") ?? false,
            ["startsWith"] = (a, b) => a?.ToString()?.StartsWith(b?.ToString() ?? "") ?? false,
            ["endsWith"] = (a, b) => a?.ToString()?.EndsWith(b?.ToString() ?? "") ?? false,
            ["in"] = (a, b) => b is IEnumerable<object> list && list.Contains(a),
            ["notIn"] = (a, b) => b is IEnumerable<object> list && !list.Contains(a),
            ["isNull"] = (a, _) => a == null,
            ["isNotNull"] = (a, _) => a != null
        };
    }

    private string GenerateViolationDetails<TEntity>(ComplianceRule rule, TEntity entity, RuleLogic logic)
    {
        var details = new
        {
            RuleName = rule.RuleName,
            Framework = rule.Framework.ToString(),
            EntitySnapshot = entity,
            ViolatedConditions = logic.Conditions,
            Timestamp = DateTime.UtcNow
        };

        return JsonSerializer.Serialize(details, new JsonSerializerOptions { WriteIndented = true });
    }
}
