namespace LaserficheAIReporting.Domain.Models;

public sealed class AuditQueryResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyList<AuditEvent> Events { get; init; } = Array.Empty<AuditEvent>();
    public int TotalCount { get; init; }
    public bool IsTruncated { get; init; }
    public DateTimeOffset RetrievedAt { get; init; } = DateTimeOffset.UtcNow;
}
