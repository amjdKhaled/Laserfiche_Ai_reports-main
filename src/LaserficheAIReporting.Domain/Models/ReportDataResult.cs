namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportDataResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyList<DocumentEntry> Entries { get; init; } = Array.Empty<DocumentEntry>();
    public int TotalCount { get; init; }
    public bool IsTruncated { get; init; }
    public string? RepositoryId { get; init; }
    public string? TemplateId { get; init; }
    public DateTimeOffset RetrievedAt { get; init; } = DateTimeOffset.UtcNow;
}
