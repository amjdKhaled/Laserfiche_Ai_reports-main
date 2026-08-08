namespace LaserficheAIReporting.Domain.Models;

public sealed class GeneratedReport
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public ReportDefinition Definition { get; init; } = new();
    public IReadOnlyList<ReportRow> Rows { get; init; } = Array.Empty<ReportRow>();
    public IReadOnlyList<string> Columns { get; init; } = Array.Empty<string>();
    public AnalyticsResult Analytics { get; init; } = new();
    public string? ExecutiveSummary { get; init; }
    public string? AIAnalysis { get; init; }
    public IReadOnlyList<string> KeyFindings { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Recommendations { get; init; } = Array.Empty<string>();
    public IReadOnlyList<EvidenceItem> Evidence { get; init; } = Array.Empty<EvidenceItem>();
    public int TotalRecords { get; init; }
    public DateTimeOffset GeneratedAt { get; init; } = DateTimeOffset.UtcNow;
    public string? GeneratedBy { get; init; }
    public TimeSpan ExecutionTime { get; init; }
    public bool HasAIAnalysis { get; init; }
}
