using LaserficheAIReporting.Application.AI;
using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace LaserficheAIReporting.AI.Mock;

/// <summary>
/// Phase 1 mock AI provider.  Returns realistic pre-scripted responses so the
/// full workflow can be exercised without a real LLM API key.
///
/// Replace with OpenAIProvider / AzureOpenAIProvider / OllamaProvider when a
/// real AI endpoint is available and the AI.Provider config value is changed.
/// </summary>
public sealed class MockAIProvider : IAIProvider
{
    private readonly ILogger<MockAIProvider> _logger;

    public MockAIProvider(ILogger<MockAIProvider> logger) => _logger = logger;

    public bool IsAvailable => true;
    public string ProviderName => "Mock";

    public Task<AIResponse> GenerateAsync(AIRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("MockAIProvider handling mode={Mode}", request.Mode);

        var response = request.Mode switch
        {
            AIRequestMode.ReportDefinitionGeneration => HandleReportGeneration(request),
            AIRequestMode.ExecutiveSummary => HandleExecutiveSummary(request),
            AIRequestMode.KeyFindings => HandleKeyFindings(request),
            _ => HandleConversation(request)
        };

        return Task.FromResult(response);
    }

    private AIResponse HandleReportGeneration(AIRequest request)
    {
        // Attempt to parse a template name from the request
        var userMsg = request.UserMessage.ToLowerInvariant();
        string? templateId = null;
        string? templateName = null;

        if (userMsg.Contains("contract"))
        {
            templateId = "template-contract";
            templateName = "Contract";
        }
        else if (userMsg.Contains("training"))
        {
            templateId = "template-training";
            templateName = "Training Request";
        }
        else if (userMsg.Contains("purchase"))
        {
            templateId = "template-purchase";
            templateName = "Purchase Request";
        }
        else if (userMsg.Contains("correspondence"))
        {
            templateId = "template-correspondence";
            templateName = "Correspondence";
        }

        if (templateId is null)
        {
            return new AIResponse
            {
                Success = false,
                Mode = AIRequestMode.ReportDefinitionGeneration,
                ProviderName = ProviderName,
                ErrorMessage = "Could not identify a Laserfiche template from your request. Please specify which type of document you want to report on (e.g. Contract, Training Request, Purchase Request)."
            };
        }

        var definition = BuildMockDefinition(request.UserMessage, templateId, templateName!);

        return new AIResponse
        {
            Success = true,
            Mode = AIRequestMode.ReportDefinitionGeneration,
            ProviderName = ProviderName,
            Content = $"I have created a report definition based on your request. The report will use the {templateName} template with the filters and groupings you described.",
            GeneratedReportDefinition = definition
        };
    }

    private static ReportDefinition BuildMockDefinition(string userMessage, string templateId, string templateName)
    {
        var def = new ReportDefinition
        {
            Name = $"{templateName} Report",
            TemplateName = templateName,
            TemplateId = templateId,
            ReportType = ReportType.Metadata
        };

        var lowerMsg = userMessage.ToLowerInvariant();

        // Infer common fields
        if (templateId == "template-contract")
        {
            def.Fields.AddRange(new[]
            {
                new ReportFieldSelection { FieldId = "f-contract-number", FieldName = "Contract Number", Order = 1 },
                new ReportFieldSelection { FieldId = "f-vendor", FieldName = "Vendor", Order = 2 },
                new ReportFieldSelection { FieldId = "f-contract-value", FieldName = "Contract Value", Order = 3 },
                new ReportFieldSelection { FieldId = "f-department", FieldName = "Department", Order = 4 },
                new ReportFieldSelection { FieldId = "f-expiration-date", FieldName = "Expiration Date", Order = 5 },
                new ReportFieldSelection { FieldId = "f-status", FieldName = "Status", Order = 6 }
            });

            if (lowerMsg.Contains("active") || lowerMsg.Contains("expir"))
                def.Filters.Add(new ReportFilter
                {
                    FieldId = "f-status", FieldName = "Status",
                    FieldDataType = FieldDataType.List,
                    Operator = FilterOperator.Equals, Value = "Active"
                });

            if (lowerMsg.Contains("90 day") || lowerMsg.Contains("next 90"))
                def.Filters.Add(new ReportFilter
                {
                    FieldId = "f-expiration-date", FieldName = "Expiration Date",
                    FieldDataType = FieldDataType.Date,
                    Operator = FilterOperator.NextDays, Value = "90"
                });

            if (lowerMsg.Contains("department") || lowerMsg.Contains("group"))
                def.Groupings.Add(new ReportGrouping { FieldId = "f-department", FieldName = "Department", Order = 1 });

            if (lowerMsg.Contains("value") || lowerMsg.Contains("sort"))
                def.Sorting.Add(new ReportSort { FieldId = "f-contract-value", FieldName = "Contract Value", Direction = SortDirection.Descending, Order = 1 });
        }

        return def;
    }

    private static AIResponse HandleExecutiveSummary(AIRequest request)
    {
        var report = request.CurrentReport;
        var analytics = request.Analytics;

        if (report is null || analytics is null)
        {
            return new AIResponse
            {
                Success = true,
                Mode = AIRequestMode.ExecutiveSummary,
                ProviderName = "Mock",
                Content = "No report data is available to summarise."
            };
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"## Executive Summary");
        sb.AppendLine();
        sb.AppendLine($"This report covers **{analytics.TotalRecords} records** from the {report.Definition.TemplateName ?? report.Definition.TemplateId} template in repository **{report.Definition.RepositoryId}**.");
        sb.AppendLine();

        if (analytics.GroupResults.Count > 0)
        {
            sb.AppendLine("### Group Distribution");
            foreach (var (group, ga) in analytics.GroupResults.Take(5))
                sb.AppendLine($"- **{group}**: {ga.RecordCount} records ({ga.PercentageOfTotal:F1}% of total)");
        }

        sb.AppendLine();
        sb.AppendLine("*Note: This summary was generated by the Mock AI Provider. Replace with a real AI provider for production use.*");

        return new AIResponse
        {
            Success = true,
            Mode = AIRequestMode.ExecutiveSummary,
            ProviderName = "Mock",
            ExecutiveSummary = sb.ToString(),
            Content = sb.ToString(),
            KeyFindings = new[]
            {
                $"Total of {analytics.TotalRecords} records found",
                analytics.GroupResults.Count > 0
                    ? $"Data is distributed across {analytics.GroupResults.Count} groups"
                    : "No groupings were applied"
            },
            Recommendations = new[]
            {
                "Review records flagged as requiring attention.",
                "Consider scheduling this report for periodic delivery."
            }
        };
    }

    private static AIResponse HandleKeyFindings(AIRequest request)
    {
        var analytics = request.Analytics;
        var findings = new List<string>();

        if (analytics is not null)
        {
            findings.Add($"Report contains {analytics.TotalRecords} total records.");

            if (analytics.Sums.Count > 0)
            {
                var topSum = analytics.Sums.OrderByDescending(x => x.Value).First();
                findings.Add($"Total {topSum.Key}: {topSum.Value:N0}");
            }

            var topGroup = analytics.GroupResults.OrderByDescending(x => x.Value.RecordCount).FirstOrDefault();
            if (topGroup.Value is not null)
                findings.Add($"Largest group: {topGroup.Key} ({topGroup.Value.RecordCount} records)");
        }

        return new AIResponse
        {
            Success = true,
            Mode = AIRequestMode.KeyFindings,
            ProviderName = "Mock",
            Content = string.Join("\n", findings.Select(f => $"- {f}")),
            KeyFindings = findings
        };
    }

    private static AIResponse HandleConversation(AIRequest request)
    {
        var userMsg = request.UserMessage.ToLowerInvariant();

        string reply;
        List<EvidenceItem> evidence = new();

        if (userMsg.Contains("summarize") || userMsg.Contains("summary") || userMsg.Contains("summarise"))
        {
            reply = "Based on the current report data, the report shows a collection of records from the selected template. " +
                    "The data has been filtered and grouped as configured. For a detailed executive summary, click the 'Generate Summary' button.";
        }
        else if (userMsg.Contains("highest") || userMsg.Contains("most") || userMsg.Contains("top"))
        {
            var analytics = request.Analytics;
            if (analytics?.GroupResults.Count > 0)
            {
                var top = analytics.GroupResults.OrderByDescending(x => x.Value.RecordCount).First();
                reply = $"Based on the current report data, **{top.Key}** has the highest count with {top.Value.RecordCount} records.";

                var topEvidence = request.CurrentReport?.Rows
                    .Where(r => r.GroupKey == top.Key).Take(5)
                    .Select(r => new EvidenceItem
                    {
                        EntryId = r.EntryId,
                        DocumentName = r.DocumentName,
                        FieldValues = r.Values,
                        WebClientUrl = r.WebClientUrl
                    }).ToList() ?? new();
                evidence.AddRange(topEvidence);
            }
            else
            {
                reply = "The current report does not contain enough grouping data to identify the top group. " +
                        "Add a grouping in the report configuration to enable this analysis.";
            }
        }
        else if (userMsg.Contains("unusual") || userMsg.Contains("anomaly") || userMsg.Contains("outlier"))
        {
            var outliers = request.Analytics?.OutlierCandidates ?? Array.Empty<string>();
            if (outliers.Count > 0)
                reply = $"Potential outliers have been identified: {string.Join(", ", outliers.Take(3))}. Review these records for accuracy.";
            else
                reply = "No unusual patterns were detected in the current report data based on the available analytics.";
        }
        else if (userMsg.Contains("recommend") || userMsg.Contains("should") || userMsg.Contains("action"))
        {
            reply = "Based on the current report data:\n\n" +
                    "1. Review records that are approaching their expiration or deadline dates.\n" +
                    "2. Investigate groups with unusually high or low record counts.\n" +
                    "3. Consider scheduling this report for automatic delivery to stakeholders.\n\n" +
                    "*These are general recommendations from the Mock AI. A real AI provider will give context-specific advice based on your data.*";
        }
        else
        {
            reply = "I have reviewed the current report data. " +
                    $"The report contains {request.Analytics?.TotalRecords ?? 0} records. " +
                    "You can ask me to summarise the findings, identify the highest group, " +
                    "look for unusual patterns, or provide recommendations.\n\n" +
                    "*This response is from the Mock AI Provider. Connect a real AI provider in Settings for intelligent analysis.*";
        }

        return new AIResponse
        {
            Success = true,
            Mode = AIRequestMode.Conversation,
            ProviderName = "Mock",
            Content = reply,
            Evidence = evidence
        };
    }
}
