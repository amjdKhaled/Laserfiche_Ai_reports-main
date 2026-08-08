namespace LaserficheAIReporting.Domain.Models;

public sealed class AIConversation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid? ReportId { get; init; }
    public string RepositoryId { get; set; } = "";
    public string? UserId { get; init; }
    public List<AIMessage> Messages { get; set; } = [];
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
