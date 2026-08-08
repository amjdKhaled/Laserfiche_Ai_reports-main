using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaserficheAIReporting.Web.Controllers;

public class TemplatesController : Controller
{
    private readonly IReportTemplateRepository _templates;
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly IRepositoryContextAccessor _repoContext;

    public TemplatesController(
        IReportTemplateRepository templates,
        ILaserficheRepositoryProvider repositoryProvider,
        IRepositoryContextAccessor repoContext)
    {
        _templates = templates;
        _repositoryProvider = repositoryProvider;
        _repoContext = repoContext;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var templates = await _templates.GetAllAsync(ct);
        return View(templates);
    }

    [HttpPost]
    public async Task<IActionResult> UseTemplate(Guid id, CancellationToken ct)
    {
        var template = await _templates.GetByIdAsync(id, ct);
        if (template is null) return NotFound();

        return RedirectToAction("Index", "ReportBuilder",
            new { templateId = template.BaseDefinition.TemplateId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var template = await _templates.GetByIdAsync(id, ct);
        if (template is null) return NotFound();
        if (template.IsSystemTemplate)
            return BadRequest(new { error = "System templates cannot be deleted." });

        await _templates.DeleteAsync(id, ct);
        return RedirectToAction(nameof(Index));
    }
}
