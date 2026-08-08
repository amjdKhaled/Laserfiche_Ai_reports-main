using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Web.ViewModels;

public sealed class ReportBuilderViewModel
{
    public string RepositoryId { get; init; } = "";
    public IReadOnlyList<TemplateDefinition> Templates { get; init; } = Array.Empty<TemplateDefinition>();
    public ReportDefinition? ExistingDefinition { get; init; }
    public string? ExistingDefinitionJson { get; init; }
}
