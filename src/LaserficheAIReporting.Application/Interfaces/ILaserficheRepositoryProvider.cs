using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public interface ILaserficheRepositoryProvider
{
    Task<IReadOnlyList<RepositoryInfo>> GetRepositoriesAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TemplateDefinition>> GetTemplatesAsync(
        string repositoryId,
        CancellationToken cancellationToken = default);

    Task<TemplateDefinition?> GetTemplateAsync(
        string repositoryId,
        string templateId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FieldDefinition>> GetTemplateFieldsAsync(
        string repositoryId,
        string templateId,
        CancellationToken cancellationToken = default);

    Task<ReportDataResult> ExecuteReadOnlyQueryAsync(
        string repositoryId,
        ReportDefinition definition,
        CancellationToken cancellationToken = default);

    Task<DocumentEntry?> GetDocumentAsync(
        string repositoryId,
        string entryId,
        CancellationToken cancellationToken = default);

    Task<bool> ValidateRepositoryAccessAsync(
        string repositoryId,
        string userId,
        CancellationToken cancellationToken = default);
}
