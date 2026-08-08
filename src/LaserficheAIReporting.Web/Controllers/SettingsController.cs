using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Infrastructure.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace LaserficheAIReporting.Web.Controllers;

public class SettingsController : Controller
{
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly IRepositoryContextAccessor _repoContext;
    private readonly IOptions<LaserficheOptions> _laserficheOptions;
    private readonly IOptions<AIOptions> _aiOptions;

    public SettingsController(
        ILaserficheRepositoryProvider repositoryProvider,
        IRepositoryContextAccessor repoContext,
        IOptions<LaserficheOptions> laserficheOptions,
        IOptions<AIOptions> aiOptions)
    {
        _repositoryProvider = repositoryProvider;
        _repoContext = repoContext;
        _laserficheOptions = laserficheOptions;
        _aiOptions = aiOptions;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var repositories = await _repositoryProvider.GetRepositoriesAsync(ct);
        ViewBag.Repositories = repositories;
        ViewBag.CurrentRepositoryId = _repoContext.GetCurrentRepositoryId();
        ViewBag.LaserficheOptions = _laserficheOptions.Value;
        ViewBag.AIOptions = _aiOptions.Value;
        return View();
    }
}
