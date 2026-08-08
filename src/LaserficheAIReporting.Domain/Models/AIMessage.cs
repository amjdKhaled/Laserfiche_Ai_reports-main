namespace LaserficheAIReporting.Domain.Models;

public sealed class AIMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Role { get; init; } = "";   // "user" | "assistant" | "system"
    public string Content { get; set; } = "";
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public IReadOnlyList<EvidenceItem> Evidence { get; init; } = Array.Empty<EvidenceItem>();
    public bool HasEvidence => Evidence.Count > 0;
}

public static class AIRole
{
    public const string User = "user";
    public const string Assistant = "assistant";
    public const string System = "system";
}
