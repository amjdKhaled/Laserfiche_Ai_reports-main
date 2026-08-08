using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LaserficheAIReporting.Web.Controllers;

public class ReportStudioController : Controller
{
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly IRepositoryContextAccessor _repoContext;
    private readonly ISavedReportRepository _savedReports;
    private readonly IReportHistoryRepository _history;
    private readonly ILaserficheAuthenticationService _auth;

    public ReportStudioController(
        ILaserficheRepositoryProvider repositoryProvider,
        IRepositoryContextAccessor repoContext,
        ISavedReportRepository savedReports,
        IReportHistoryRepository history,
        ILaserficheAuthenticationService auth)
    {
        _repositoryProvider = repositoryProvider;
        _repoContext = repoContext;
        _savedReports = savedReports;
        _history = history;
        _auth = auth;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var user = await _auth.GetCurrentUserAsync(HttpContext, ct);
        var repositories = await _repositoryProvider.GetRepositoriesAsync(ct);
        var currentRepoId = _repoContext.GetCurrentRepositoryId() ?? repositories.FirstOrDefault()?.Id ?? "";
        var recentReports = await _savedReports.GetAllAsync(cancellationToken: ct);
        var recentHistory = await _history.GetRecentAsync(5, cancellationToken: ct);

        var vm = new ReportStudioViewModel
        {
            CurrentRepositoryId = currentRepoId,
            CurrentRepositoryName = repositories.FirstOrDefault(r => r.Id == currentRepoId)?.DisplayName ?? currentRepoId,
            Repositories = repositories,
            RecentSavedReports = recentReports.Take(5).ToList(),
            RecentHistory = recentHistory.ToList(),
            UserDisplayName = user?.DisplayName ?? "Guest",
            IsDevelopmentMode = true
        };

        return View(vm);
    }

    [HttpPost]
    public IActionResult SwitchRepository(string repositoryId)
    {
        if (!string.IsNullOrWhiteSpace(repositoryId))
            _repoContext.SetRepositoryId(repositoryId);
        return RedirectToAction(nameof(Index));
    }
}
