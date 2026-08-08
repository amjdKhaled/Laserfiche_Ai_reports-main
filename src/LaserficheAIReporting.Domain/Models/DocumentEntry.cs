namespace LaserficheAIReporting.Domain.Models;

public sealed class DocumentEntry
{
    public string EntryId { get; init; } = "";
    public string Name { get; init; } = "";
    public string RepositoryId { get; init; } = "";
    public string? TemplateId { get; init; }
    public string? TemplateName { get; init; }
    public string? FolderPath { get; init; }
    public DateTimeOffset? CreatedDate { get; init; }
    public DateTimeOffset? LastModifiedDate { get; init; }
    public string? CreatedBy { get; init; }
    public string? LastModifiedBy { get; init; }
    public Dictionary<string, string?> FieldValues { get; init; } = [];
    public string? WebClientUrl { get; init; }
}
