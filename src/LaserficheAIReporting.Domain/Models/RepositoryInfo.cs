namespace LaserficheAIReporting.Domain.Models;

public sealed class RepositoryInfo
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string DisplayName { get; init; } = "";
    public string? Description { get; init; }
    public bool IsAvailable { get; init; } = true;
}
