using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Application.Validation;
using LaserficheAIReporting.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaserficheAIReporting.Web.Controllers;

/// <summary>
/// JSON API endpoints consumed by the frontend JavaScript.
/// Handles template/field lookups and filter operator queries.
/// </summary>
[Route("api")]
[ApiController]
public class ApiController : ControllerBase
{
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly IRepositoryContextAccessor _repoContext;

    public ApiController(
        ILaserficheRepositoryProvider repositoryProvider,
        IRepositoryContextAccessor repoContext)
    {
        _repositoryProvider = repositoryProvider;
        _repoContext = repoContext;
    }

    [HttpGet("templates")]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
    {
        var repoId = _repoContext.GetCurrentRepositoryId() ?? "";
        var templates = await _repositoryProvider.GetTemplatesAsync(repoId, ct);
        return Ok(templates.Select(t => new { t.Id, t.Name, t.Description }));
    }

    [HttpGet("templates/{templateId}/fields")]
    public async Task<IActionResult> GetFields(string templateId, CancellationToken ct)
    {
        var repoId = _repoContext.GetCurrentRepositoryId() ?? "";
        var fields = await _repositoryProvider.GetTemplateFieldsAsync(repoId, templateId, ct);
        return Ok(fields);
    }

    [HttpGet("filters/operators")]
    public IActionResult GetFilterOperators([FromQuery] FieldDataType dataType)
    {
        var operators = ReportDefinitionValidator.GetAllowedOperators(dataType)
            .Select(op => new { Value = (int)op, Name = op.ToString() });
        return Ok(operators);
    }

    [HttpGet("repositories")]
    public async Task<IActionResult> GetRepositories(CancellationToken ct)
    {
        var repos = await _repositoryProvider.GetRepositoriesAsync(ct);
        return Ok(repos);
    }

    [HttpPost("validate")]
    public IActionResult ValidateDefinition([FromBody] ReportDefinition definition)
    {
        if (definition is null) return BadRequest();
        var result = ReportDefinitionValidator.Validate(definition);
        return Ok(new { result.IsValid, result.Errors });
    }
}
