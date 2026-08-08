using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Application.Services;
using LaserficheAIReporting.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LaserficheAIReporting.Web.Controllers;

public class MyReportsController : Controller
{
    private readonly ISavedReportRepository _savedReports;
    private readonly ILaserficheAuthenticationService _auth;
    private readonly ReportBuilderService _reportBuilderService;
    private readonly IRepositoryContextAccessor _repoContext;

    public MyReportsController(
        ISavedReportRepository savedReports,
        ILaserficheAuthenticationService auth,
        ReportBuilderService reportBuilderService,
        IRepositoryContextAccessor repoContext)
    {
        _savedReports = savedReports;
        _auth = auth;
        _reportBuilderService = reportBuilderService;
        _repoContext = repoContext;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var reports = await _savedReports.GetAllAsync(cancellationToken: ct);
        return View(reports);
    }

    [HttpPost]
    public async Task<IActionResult> Run(Guid id, CancellationToken ct)
    {
        var saved = await _savedReports.GetByIdAsync(id, ct);
        if (saved is null) return NotFound();

        var user = await _auth.GetCurrentUserAsync(HttpContext, ct);
        if (user is null) return Unauthorized();

        saved.Definition.RepositoryId = _repoContext.GetCurrentRepositoryId() ?? saved.Definition.RepositoryId;
        var result = await _reportBuilderService.GenerateReportAsync(saved.Definition, user, ct);

        if (!result.Success)
            return BadRequest(new { errors = result.ValidationErrors });

        await _savedReports.IncrementRunCountAsync(id, ct);
        HttpContext.Session.SetString("CurrentReport", JsonSerializer.Serialize(result.Report));
        return RedirectToAction("Index", "ReportViewer");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _savedReports.DeleteAsync(id, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleFavorite(Guid id, CancellationToken ct)
    {
        var report = await _savedReports.GetByIdAsync(id, ct);
        if (report is null) return NotFound();
        report.IsFavorite = !report.IsFavorite;
        await _savedReports.SaveAsync(report, ct);
        return Ok(new { isFavorite = report.IsFavorite });
    }
}
