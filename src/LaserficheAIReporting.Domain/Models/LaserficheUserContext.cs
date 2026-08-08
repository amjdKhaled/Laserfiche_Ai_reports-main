namespace LaserficheAIReporting.Domain.Models;

public sealed class LaserficheUserContext
{
    public string UserId { get; init; } = "";
    public string UserName { get; init; } = "";
    public string DisplayName { get; init; } = "";
    public string? Email { get; init; }
    public string RepositoryId { get; init; } = "";
    public IReadOnlyList<string> Roles { get; init; } = Array.Empty<string>();
    public bool IsAuthenticated { get; init; }
    public DateTimeOffset AuthenticatedAt { get; init; }
}
