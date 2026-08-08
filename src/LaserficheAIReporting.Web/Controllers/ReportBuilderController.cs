using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Application.Services;
using LaserficheAIReporting.Application.Validation;
using LaserficheAIReporting.Domain.Models;
using LaserficheAIReporting.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LaserficheAIReporting.Web.Controllers;

public class ReportBuilderController : Controller
{
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly IRepositoryContextAccessor _repoContext;
    private readonly ILaserficheAuthenticationService _auth;
    private readonly ReportBuilderService _reportBuilderService;
    private readonly AIReportBuilderService _aiReportBuilderService;
    private readonly ISavedReportRepository _savedReports;

    public ReportBuilderController(
        ILaserficheRepositoryProvider repositoryProvider,
        IRepositoryContextAccessor repoContext,
        ILaserficheAuthenticationService auth,
        ReportBuilderService reportBuilderService,
        AIReportBuilderService aiReportBuilderService,
        ISavedReportRepository savedReports)
    {
        _repositoryProvider = repositoryProvider;
        _repoContext = repoContext;
        _auth = auth;
        _reportBuilderService = reportBuilderService;
        _aiReportBuilderService = aiReportBuilderService;
        _savedReports = savedReports;
    }

    public async Task<IActionResult> Index(string? savedReportId = null, CancellationToken ct = default)
    {
        var repositoryId = _repoContext.GetCurrentRepositoryId() ?? "";
        var templates = await _repositoryProvider.GetTemplatesAsync(repositoryId, ct);

        ReportDefinition? existingDefinition = null;
        if (savedReportId != null && Guid.TryParse(savedReportId, out var rid))
        {
            var saved = await _savedReports.GetByIdAsync(rid, ct);
            existingDefinition = saved?.Definition;
        }

        var vm = new ReportBuilderViewModel
        {
            RepositoryId = repositoryId,
            Templates = templates,
            ExistingDefinition = existingDefinition,
            ExistingDefinitionJson = existingDefinition is not null
                ? JsonSerializer.Serialize(existingDefinition)
                : null
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> GetTemplateFields(string templateId, CancellationToken ct)
    {
        var repositoryId = _repoContext.GetCurrentRepositoryId() ?? "";
        var fields = await _repositoryProvider.GetTemplateFieldsAsync(repositoryId, templateId, ct);
        return Json(fields);
    }

    [HttpPost]
    public async Task<IActionResult> Generate([FromBody] ReportDefinition definition, CancellationToken ct)
    {
        if (definition is null)
            return BadRequest(new { error = "Report definition is required." });

        var repositoryId = _repoContext.GetCurrentRepositoryId() ?? "";
        definition.RepositoryId = repositoryId;

        var validation = ReportDefinitionValidator.Validate(definition);
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors });

        var user = await _auth.GetCurrentUserAsync(HttpContext, ct);
        if (user is null)
            return Unauthorized();

        var result = await _reportBuilderService.GenerateReportAsync(definition, user, ct);
        if (!result.Success)
            return BadRequest(new { errors = result.ValidationErrors });

        // Store in session for the viewer
        HttpContext.Session.SetString("CurrentReport",
            JsonSerializer.Serialize(result.Report));

        return Ok(new { reportId = result.Report!.Id });
    }

    [HttpPost]
    public async Task<IActionResult> GenerateFromAI([FromBody] AIReportRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request?.Prompt))
            return BadRequest(new { error = "Prompt is required." });

        var repositoryId = _repoContext.GetCurrentRepositoryId() ?? "";
        var user = await _auth.GetCurrentUserAsync(HttpContext, ct);
        if (user is null) return Unauthorized();

        var result = await _aiReportBuilderService.BuildFromNaturalLanguageAsync(
            request.Prompt, repositoryId, user, ct);

        if (!result.Success)
            return BadRequest(new { error = result.ErrorMessage });

        return Ok(new
        {
            definition = result.Definition,
            summary = result.AISummary
        });
    }

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] SaveReportRequest request, CancellationToken ct)
    {
        if (request?.Definition is null)
            return BadRequest(new { error = "Definition required." });

        var user = await _auth.GetCurrentUserAsync(HttpContext, ct);
        var saved = new SavedReport
        {
            Name = request.Name ?? request.Definition.Name,
            Description = request.Description,
            RepositoryId = _repoContext.GetCurrentRepositoryId() ?? "",
            Definition = request.Definition,
            CreatedBy = user?.UserId
        };

        await _savedReports.SaveAsync(saved, ct);
        return Ok(new { id = saved.Id });
    }
}

public sealed class AIReportRequest
{
    public string? Prompt { get; set; }
}

public sealed class SaveReportRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public ReportDefinition? Definition { get; set; }
}
