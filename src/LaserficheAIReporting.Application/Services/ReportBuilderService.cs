using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Application.Validation;
using LaserficheAIReporting.Domain.Models;
using Microsoft.Extensions.Logging;

namespace LaserficheAIReporting.Application.Services;

public sealed class ReportBuilderService
{
    private readonly IReportEngine _reportEngine;
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly IReportHistoryRepository _historyRepository;
    private readonly ILogger<ReportBuilderService> _logger;

    public ReportBuilderService(
        IReportEngine reportEngine,
        ILaserficheRepositoryProvider repositoryProvider,
        IReportHistoryRepository historyRepository,
        ILogger<ReportBuilderService> logger)
    {
        _reportEngine = reportEngine;
        _repositoryProvider = repositoryProvider;
        _historyRepository = historyRepository;
        _logger = logger;
    }

    public async Task<ReportGenerationResult> GenerateReportAsync(
        ReportDefinition definition,
        LaserficheUserContext userContext,
        CancellationToken cancellationToken = default)
    {
        var validation = ReportDefinitionValidator.Validate(definition);
        if (!validation.IsValid)
        {
            return new ReportGenerationResult
            {
                Success = false,
                ValidationErrors = validation.Errors
            };
        }

        var historyEntry = new ReportExecutionHistory
        {
            ReportName = definition.Name,
            RepositoryId = definition.RepositoryId,
            UserId = userContext.UserId,
            UserName = userContext.UserName,
            ReportDefinitionJson = System.Text.Json.JsonSerializer.Serialize(definition)
        };

        historyEntry = await _historyRepository.AddAsync(historyEntry, cancellationToken);

        try
        {
            _logger.LogInformation("Generating report '{Name}' for repository '{Repo}'",
                definition.Name, definition.RepositoryId);

            var report = await _reportEngine.GenerateAsync(definition, userContext, cancellationToken);

            historyEntry.CompletedAt = DateTimeOffset.UtcNow;
            historyEntry.IsSuccess = true;
            historyEntry.RecordCount = report.TotalRecords;
            historyEntry.HasAIAnalysis = report.HasAIAnalysis;
            await _historyRepository.UpdateAsync(historyEntry, cancellationToken);

            return new ReportGenerationResult { Success = true, Report = report };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Report generation failed for '{Name}'", definition.Name);
            historyEntry.CompletedAt = DateTimeOffset.UtcNow;
            historyEntry.IsSuccess = false;
            historyEntry.ErrorSummary = ex.Message;
            await _historyRepository.UpdateAsync(historyEntry, cancellationToken);

            return new ReportGenerationResult
            {
                Success = false,
                ValidationErrors = new[] { "Report generation failed. Please try again." }
            };
        }
    }
}

public sealed class ReportGenerationResult
{
    public bool Success { get; init; }
    public GeneratedReport? Report { get; init; }
    public IReadOnlyList<string> ValidationErrors { get; init; } = Array.Empty<string>();
}
