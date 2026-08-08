namespace LaserficheAIReporting.Domain.Models;

public sealed class SavedReport
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string RepositoryId { get; set; } = "";
    public ReportDefinition Definition { get; set; } = new();
    public string? CreatedBy { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ModifiedAt { get; set; } = DateTimeOffset.UtcNow;
    public bool IsFavorite { get; set; }
    public string? Tags { get; set; }
    public int RunCount { get; set; }
    public DateTimeOffset? LastRunAt { get; set; }
}
