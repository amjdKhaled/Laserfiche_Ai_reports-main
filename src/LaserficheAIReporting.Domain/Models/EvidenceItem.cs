namespace LaserficheAIReporting.Domain.Models;

public sealed class EvidenceItem
{
    public string EntryId { get; init; } = "";
    public string DocumentName { get; init; } = "";
    public string RepositoryId { get; init; } = "";
    public Dictionary<string, string?> FieldValues { get; init; } = [];
    public string? WebClientUrl { get; init; }
    public string? FolderPath { get; init; }
    public string? SupportingFact { get; init; }
}
