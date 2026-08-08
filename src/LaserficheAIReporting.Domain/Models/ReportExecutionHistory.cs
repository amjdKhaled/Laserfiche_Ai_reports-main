namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportExecutionHistory
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid? SavedReportId { get; init; }
    public string ReportName { get; init; } = "";
    public string RepositoryId { get; init; } = "";
    public string? UserId { get; init; }
    public string? UserName { get; init; }
    public DateTimeOffset StartedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CompletedAt { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorSummary { get; set; }
    public int RecordCount { get; set; }
    public bool HasAIAnalysis { get; set; }
    public string? ReportDefinitionJson { get; init; }
    public TimeSpan? Duration => CompletedAt.HasValue ? CompletedAt.Value - StartedAt : null;
}
