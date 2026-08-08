using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Web.ViewModels;

public sealed class CatalogViewModel
{
    public string RepositoryId { get; init; } = "";
    public IReadOnlyList<TemplateDefinition> Templates { get; init; } = Array.Empty<TemplateDefinition>();
}
