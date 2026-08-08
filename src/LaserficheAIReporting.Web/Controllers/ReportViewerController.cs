using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Application.Services;
using LaserficheAIReporting.Domain.Models;
using LaserficheAIReporting.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LaserficheAIReporting.Web.Controllers;

public class ReportViewerController : Controller
{
    private readonly ReportBuilderService _reportBuilderService;
    private readonly ILaserficheAuthenticationService _auth;
    private readonly IRepositoryContextAccessor _repoContext;

    public ReportViewerController(
        ReportBuilderService reportBuilderService,
        ILaserficheAuthenticationService auth,
        IRepositoryContextAccessor repoContext)
    {
        _reportBuilderService = reportBuilderService;
        _auth = auth;
        _repoContext = repoContext;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        GeneratedReport? report = null;

        var reportJson = HttpContext.Session.GetString("CurrentReport");
        if (!string.IsNullOrEmpty(reportJson))
        {
            report = JsonSerializer.Deserialize<GeneratedReport>(reportJson);
        }

        if (report is null)
            return RedirectToAction("Index", "ReportStudio");

        var vm = new ReportViewerViewModel
        {
            Report = report,
            HasAIPanel = true
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Regenerate([FromBody] ReportDefinition definition, CancellationToken ct)
    {
        if (definition is null) return BadRequest();

        definition.RepositoryId = _repoContext.GetCurrentRepositoryId() ?? definition.RepositoryId;
        var user = await _auth.GetCurrentUserAsync(HttpContext, ct);
        if (user is null) return Unauthorized();

        var result = await _reportBuilderService.GenerateReportAsync(definition, user, ct);
        if (!result.Success)
            return BadRequest(new { errors = result.ValidationErrors });

        HttpContext.Session.SetString("CurrentReport",
            JsonSerializer.Serialize(result.Report));

        return Ok(new { success = true });
    }
}
