using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using LaserficheAIReporting.Laserfiche.Mock.MockData;
using LaserficheAIReporting.Reporting.Filters;
using Microsoft.Extensions.Logging;

namespace LaserficheAIReporting.Laserfiche.Mock;

/// <summary>
/// Phase 1 mock repository provider.  Returns realistic synthetic data
/// so the full report workflow can be exercised without a Laserfiche server.
///
/// TODO: Replace with RealLaserficheRepositoryProvider when:
///   - Repository API V2 base URL is confirmed
///   - Authentication mechanism is confirmed
///   - API endpoint details have been verified
///
/// Never invent Repository API endpoints — create stubs here and replace.
/// </summary>
public sealed class MockLaserficheRepositoryProvider : ILaserficheRepositoryProvider
{
    private readonly ILogger<MockLaserficheRepositoryProvider> _logger;

    public MockLaserficheRepositoryProvider(ILogger<MockLaserficheRepositoryProvider> logger)
        => _logger = logger;

    public Task<IReadOnlyList<RepositoryInfo>> GetRepositoriesAsync(CancellationToken ct = default)
    {
        _logger.LogDebug("MockRepositoryProvider: returning {Count} repositories", MockRepositoryData.Repositories.Count);
        return Task.FromResult(MockRepositoryData.Repositories);
    }

    public Task<IReadOnlyList<TemplateDefinition>> GetTemplatesAsync(string repositoryId, CancellationToken ct = default)
    {
        _logger.LogDebug("MockRepositoryProvider: returning templates for '{Repo}'", repositoryId);
        return Task.FromResult(MockRepositoryData.Templates);
    }

    public Task<TemplateDefinition?> GetTemplateAsync(string repositoryId, string templateId, CancellationToken ct = default)
    {
        var template = MockRepositoryData.Templates.FirstOrDefault(t => t.Id == templateId);
        return Task.FromResult(template);
    }

    public Task<IReadOnlyList<FieldDefinition>> GetTemplateFieldsAsync(
        string repositoryId, string templateId, CancellationToken ct = default)
    {
        var template = MockRepositoryData.Templates.FirstOrDefault(t => t.Id == templateId);
        IReadOnlyList<FieldDefinition> fields = template?.Fields ?? Array.Empty<FieldDefinition>();
        return Task.FromResult(fields);
    }

    public Task<DocumentEntry?> GetDocumentAsync(string repositoryId, string entryId, CancellationToken ct = default)
    {
        var doc = MockRepositoryData.GetDocuments(repositoryId).FirstOrDefault(d => d.EntryId == entryId);
        return Task.FromResult(doc);
    }

    public Task<bool> ValidateRepositoryAccessAsync(string repositoryId, string userId, CancellationToken ct = default)
    {
        var exists = MockRepositoryData.Repositories.Any(r => r.Id == repositoryId);
        return Task.FromResult(exists);
    }

    public Task<ReportDataResult> ExecuteReadOnlyQueryAsync(
        string repositoryId,
        ReportDefinition definition,
        CancellationToken ct = default)
    {
        _logger.LogInformation("MockRepositoryProvider: executing query for template '{Template}' in '{Repo}'",
            definition.TemplateId, repositoryId);

        var allDocs = MockRepositoryData.GetDocuments(repositoryId);

        // Filter by template
        var filtered = string.IsNullOrWhiteSpace(definition.TemplateId)
            ? allDocs.ToList()
            : allDocs.Where(d => d.TemplateId == definition.TemplateId).ToList();

        // Apply report filters
        foreach (var filter in definition.Filters)
            filtered = filtered.Where(doc => FilterEvaluator.Evaluate(doc, filter)).ToList();

        // Apply max records
        var maxRecords = definition.MaxRecords ?? 5000;
        var truncated = filtered.Count > maxRecords;
        if (truncated) filtered = filtered.Take(maxRecords).ToList();

        return Task.FromResult(new ReportDataResult
        {
            Success = true,
            Entries = filtered,
            TotalCount = filtered.Count,
            IsTruncated = truncated,
            RepositoryId = repositoryId,
            TemplateId = definition.TemplateId
        });
    }
}
