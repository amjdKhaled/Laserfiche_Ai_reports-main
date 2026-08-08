using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.AI;

public sealed class AIResponse
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public string Content { get; init; } = "";
    public IReadOnlyList<EvidenceItem> Evidence { get; init; } = Array.Empty<EvidenceItem>();
    public Domain.Models.ReportDefinition? GeneratedReportDefinition { get; init; }
    public IReadOnlyList<string> KeyFindings { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Recommendations { get; init; } = Array.Empty<string>();
    public string? ExecutiveSummary { get; init; }
    public AIRequestMode Mode { get; init; }
    public string ProviderName { get; init; } = "";
}
