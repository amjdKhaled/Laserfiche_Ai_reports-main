using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Web.ViewModels;

public sealed class ReportStudioViewModel
{
    public string CurrentRepositoryId { get; init; } = "";
    public string CurrentRepositoryName { get; init; } = "";
    public IReadOnlyList<RepositoryInfo> Repositories { get; init; } = Array.Empty<RepositoryInfo>();
    public IReadOnlyList<SavedReport> RecentSavedReports { get; init; } = Array.Empty<SavedReport>();
    public IReadOnlyList<ReportExecutionHistory> RecentHistory { get; init; } = Array.Empty<ReportExecutionHistory>();
    public string UserDisplayName { get; init; } = "";
    public bool IsDevelopmentMode { get; init; }
}
