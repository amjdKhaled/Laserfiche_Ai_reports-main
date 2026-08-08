namespace LaserficheAIReporting.Domain.Models;

public sealed class AuditEvent
{
    public string EventId { get; init; } = "";
    public string EventType { get; init; } = "";
    public string RepositoryId { get; init; } = "";
    public string? EntryId { get; init; }
    public string? DocumentName { get; init; }
    public string? FolderPath { get; init; }
    public string? UserId { get; init; }
    public string? UserName { get; init; }
    public DateTimeOffset OccurredAt { get; init; }
    public Dictionary<string, string?> Details { get; init; } = [];
    public string? IPAddress { get; init; }
    public bool WasSuccessful { get; init; } = true;
}
