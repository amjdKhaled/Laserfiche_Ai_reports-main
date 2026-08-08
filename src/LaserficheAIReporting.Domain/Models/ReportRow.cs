namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportRow
{
    public string EntryId { get; init; } = "";
    public string DocumentName { get; init; } = "";
    public Dictionary<string, string?> Values { get; init; } = [];
    public string? GroupKey { get; init; }
    public string? WebClientUrl { get; init; }
    public bool IsGroupHeader { get; init; }
    public int? GroupRowCount { get; init; }
}
