using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Web.ViewModels;

public sealed class ReportViewerViewModel
{
    public GeneratedReport Report { get; init; } = new();
    public bool HasAIPanel { get; init; } = true;
}
