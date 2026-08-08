using LaserficheAIReporting.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LaserficheAIReporting.Web.Controllers;

public class ReportHistoryController : Controller
{
    private readonly IReportHistoryRepository _history;

    public ReportHistoryController(IReportHistoryRepository history)
        => _history = history;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var history = await _history.GetRecentAsync(100, cancellationToken: ct);
        return View(history);
    }
}
