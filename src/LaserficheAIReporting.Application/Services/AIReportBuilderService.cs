using LaserficheAIReporting.Application.AI;
using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Application.Validation;
using LaserficheAIReporting.Domain.Models;
using Microsoft.Extensions.Logging;

namespace LaserficheAIReporting.Application.Services;

/// <summary>
/// Converts a natural-language request into a validated ReportDefinition using the
/// configured AI provider.  The AI never touches Laserfiche directly — it receives
/// only the available templates/fields and returns a structured definition that is
/// fully validated before use.
/// </summary>
public sealed class AIReportBuilderService
{
    private readonly IAIProvider _aiProvider;
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly ILogger<AIReportBuilderService> _logger;

    public AIReportBuilderService(
        IAIProvider aiProvider,
        ILaserficheRepositoryProvider repositoryProvider,
        ILogger<AIReportBuilderService> logger)
    {
        _aiProvider = aiProvider;
        _repositoryProvider = repositoryProvider;
        _logger = logger;
    }

    public async Task<AIReportBuildResult> BuildFromNaturalLanguageAsync(
        string userRequest,
        string repositoryId,
        LaserficheUserContext userContext,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("AI report build requested: '{Request}' on repo '{Repo}'",
            userRequest, repositoryId);

        var templates = await _repositoryProvider.GetTemplatesAsync(repositoryId, cancellationToken);

        var systemPrompt = BuildSystemPrompt(templates);

        var aiRequest = new AIRequest
        {
            SystemPrompt = systemPrompt,
            UserMessage = userRequest,
            Mode = AIRequestMode.ReportDefinitionGeneration
        };

        var response = await _aiProvider.GenerateAsync(aiRequest, cancellationToken);

        if (!response.Success)
        {
            return new AIReportBuildResult
            {
                Success = false,
                ErrorMessage = response.ErrorMessage ?? "AI provider did not return a result."
            };
        }

        if (response.GeneratedReportDefinition is null)
        {
            return new AIReportBuildResult
            {
                Success = false,
                ErrorMessage = "The AI could not interpret your request as a report definition. Please try rephrasing or use the manual builder."
            };
        }

        var definition = response.GeneratedReportDefinition;
        definition.RepositoryId = repositoryId;
        definition.CreatedBy = userContext.UserId;

        var validation = ReportDefinitionValidator.Validate(definition);
        if (!validation.IsValid)
        {
            _logger.LogWarning("AI-generated report definition failed validation: {Errors}",
                string.Join("; ", validation.Errors));
            return new AIReportBuildResult
            {
                Success = false,
                ErrorMessage = "The AI generated a report that failed validation: " +
                               string.Join("; ", validation.Errors),
                PartialDefinition = definition
            };
        }

        return new AIReportBuildResult
        {
            Success = true,
            Definition = definition,
            AISummary = response.Content
        };
    }

    private static string BuildSystemPrompt(IReadOnlyList<TemplateDefinition> templates)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("You are an expert reporting assistant for Laserfiche document management.");
        sb.AppendLine("Convert the user's natural-language report request into a structured ReportDefinition JSON.");
        sb.AppendLine("You must only reference templates and fields from the catalog below.");
        sb.AppendLine("Never invent templates, fields, or operators that are not listed.");
        sb.AppendLine();
        sb.AppendLine("Available templates and fields:");

        foreach (var template in templates)
        {
            sb.AppendLine($"Template: {template.Name} (ID: {template.Id})");
            foreach (var field in template.Fields)
                sb.AppendLine($"  - {field.Name} (ID: {field.Id}, Type: {field.DataType})");
        }

        sb.AppendLine();
        sb.AppendLine("Respond with JSON matching the ReportDefinition schema.");
        return sb.ToString();
    }
}

public sealed class AIReportBuildResult
{
    public bool Success { get; init; }
    public ReportDefinition? Definition { get; init; }
    public ReportDefinition? PartialDefinition { get; init; }
    public string? ErrorMessage { get; init; }
    public string? AISummary { get; init; }
}
