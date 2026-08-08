using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LaserficheAIReporting.Web.Controllers;

public class CatalogController : Controller
{
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly IRepositoryContextAccessor _repoContext;

    public CatalogController(
        ILaserficheRepositoryProvider repositoryProvider,
        IRepositoryContextAccessor repoContext)
    {
        _repositoryProvider = repositoryProvider;
        _repoContext = repoContext;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var repositoryId = _repoContext.GetCurrentRepositoryId() ?? "";
        var templates = await _repositoryProvider.GetTemplatesAsync(repositoryId, ct);

        var vm = new CatalogViewModel
        {
            RepositoryId = repositoryId,
            Templates = templates
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> GetFields(string templateId, CancellationToken ct)
    {
        var repositoryId = _repoContext.GetCurrentRepositoryId() ?? "";
        var fields = await _repositoryProvider.GetTemplateFieldsAsync(repositoryId, templateId, ct);
        return Json(fields);
    }
}
