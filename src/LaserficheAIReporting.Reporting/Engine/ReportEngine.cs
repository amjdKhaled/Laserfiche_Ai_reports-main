using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using LaserficheAIReporting.Reporting.Analytics;
using Microsoft.Extensions.Logging;

namespace LaserficheAIReporting.Reporting.Engine;

public sealed class ReportEngine : IReportEngine
{
    private readonly ILaserficheRepositoryProvider _repositoryProvider;
    private readonly ILaserficheAuditProvider _auditProvider;
    private readonly ILaserficheWebLinkBuilder _linkBuilder;
    private readonly IAnalyticsEngine _analyticsEngine;
    private readonly IAIProvider _aiProvider;
    private readonly ILogger<ReportEngine> _logger;

    public ReportEngine(
        ILaserficheRepositoryProvider repositoryProvider,
        ILaserficheAuditProvider auditProvider,
        ILaserficheWebLinkBuilder linkBuilder,
        IAnalyticsEngine analyticsEngine,
        IAIProvider aiProvider,
        ILogger<ReportEngine> logger)
    {
        _repositoryProvider = repositoryProvider;
        _auditProvider = auditProvider;
        _linkBuilder = linkBuilder;
        _analyticsEngine = analyticsEngine;
        _aiProvider = aiProvider;
        _logger = logger;
    }

    public async Task<GeneratedReport> GenerateAsync(
        ReportDefinition definition,
        LaserficheUserContext userContext,
        CancellationToken cancellationToken = default)
    {
        var start = DateTimeOffset.UtcNow;
        _logger.LogInformation("Report engine: generating '{Name}' for repo '{Repo}'",
            definition.Name, definition.RepositoryId);

        // ── 1. Fetch data ──────────────────────────────────────────────────────
        ReportDataResult dataResult;

        if (definition.ReportType == ReportType.Audit)
        {
            dataResult = await FetchAuditDataAsync(definition, cancellationToken);
        }
        else
        {
            dataResult = await _repositoryProvider.ExecuteReadOnlyQueryAsync(
                definition.RepositoryId, definition, cancellationToken);
        }

        if (!dataResult.Success)
        {
            throw new InvalidOperationException(
                dataResult.ErrorMessage ?? "Data retrieval failed.");
        }

        // ── 2. Sort ────────────────────────────────────────────────────────────
        var entries = ApplySorting(dataResult.Entries, definition.Sorting);

        // ── 3. Build rows with group headers ──────────────────────────────────
        var columns = BuildColumnList(definition);
        var rows = BuildRows(entries, definition, columns);

        // ── 4. Analytics ──────────────────────────────────────────────────────
        var analytics = _analyticsEngine.Calculate(entries, definition);

        // ── 5. Evidence items ─────────────────────────────────────────────────
        var evidence = BuildEvidence(entries, definition);

        // ── 6. AI analysis ────────────────────────────────────────────────────
        string? executiveSummary = null;
        IReadOnlyList<string> keyFindings = Array.Empty<string>();
        IReadOnlyList<string> recommendations = Array.Empty<string>();
        bool hasAI = false;

        var partialReport = new GeneratedReport
        {
            Definition = definition,
            Rows = rows,
            Columns = columns,
            Analytics = analytics,
            Evidence = evidence,
            TotalRecords = entries.Count,
            GeneratedAt = start,
            GeneratedBy = userContext.UserName
        };

        if (_aiProvider.IsAvailable)
        {
            try
            {
                var summaryResponse = await _aiProvider.GenerateAsync(
                    new Application.AI.AIRequest
                    {
                        Mode = Application.AI.AIRequestMode.ExecutiveSummary,
                        CurrentReport = partialReport,
                        Analytics = analytics,
                        SystemPrompt = "Generate a professional executive summary for this Laserfiche report."
                    }, cancellationToken);

                if (summaryResponse.Success)
                {
                    executiveSummary = summaryResponse.ExecutiveSummary ?? summaryResponse.Content;
                    keyFindings = summaryResponse.KeyFindings;
                    recommendations = summaryResponse.Recommendations;
                    hasAI = true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "AI summary generation failed — continuing without AI analysis");
            }
        }

        var elapsed = DateTimeOffset.UtcNow - start;

        return new GeneratedReport
        {
            Definition = definition,
            Rows = rows,
            Columns = columns,
            Analytics = analytics,
            Evidence = evidence,
            ExecutiveSummary = executiveSummary,
            KeyFindings = keyFindings,
            Recommendations = recommendations,
            TotalRecords = entries.Count,
            GeneratedAt = start,
            GeneratedBy = userContext.UserName,
            ExecutionTime = elapsed,
            HasAIAnalysis = hasAI
        };
    }

    private async Task<ReportDataResult> FetchAuditDataAsync(
        ReportDefinition definition, CancellationToken ct)
    {
        var query = new AuditQueryDefinition
        {
            RepositoryId = definition.RepositoryId,
            MaxResults = definition.MaxRecords ?? 2000
        };

        // Map date filters from definition to audit query
        var dateFilter = definition.Filters.FirstOrDefault(f =>
            f.FieldDataType is FieldDataType.Date or FieldDataType.DateTime);
        if (dateFilter is not null)
        {
            if (dateFilter.Operator == FilterOperator.LastDays &&
                int.TryParse(dateFilter.Value, out var days))
                query = query with { FromDate = DateTimeOffset.UtcNow.AddDays(-days) };
        }

        var auditResult = await _auditProvider.QueryEventsAsync(query, ct);

        if (!auditResult.Success)
            return new ReportDataResult { Success = false, ErrorMessage = auditResult.ErrorMessage };

        // Convert audit events to document entries for the report engine
        var entries = auditResult.Events.Select(e => new DocumentEntry
        {
            EntryId = e.EntryId ?? e.EventId,
            Name = e.DocumentName ?? e.EventType,
            RepositoryId = e.RepositoryId,
            FolderPath = e.FolderPath,
            FieldValues = new Dictionary<string, string?>
            {
                ["Event Type"] = e.EventType,
                ["User"]       = e.UserName ?? e.UserId,
                ["Date"]       = e.OccurredAt.ToString("yyyy-MM-dd HH:mm"),
                ["Document"]   = e.DocumentName,
                ["Folder"]     = e.FolderPath,
                ["Status"]     = e.WasSuccessful ? "Success" : "Failed"
            }.Concat(e.Details).ToDictionary(x => x.Key, x => x.Value)
        }).ToList();

        return new ReportDataResult
        {
            Success = true,
            Entries = entries,
            TotalCount = entries.Count
        };
    }

    private static IReadOnlyList<DocumentEntry> ApplySorting(
        IReadOnlyList<DocumentEntry> entries,
        IReadOnlyList<ReportSort> sorting)
    {
        if (sorting.Count == 0) return entries;

        IOrderedEnumerable<DocumentEntry>? ordered = null;
        foreach (var sort in sorting.OrderBy(s => s.Order))
        {
            var fieldName = sort.FieldName;
            if (ordered is null)
            {
                ordered = sort.Direction == SortDirection.Descending
                    ? entries.OrderByDescending(e => SortKey(e, fieldName))
                    : entries.OrderBy(e => SortKey(e, fieldName));
            }
            else
            {
                ordered = sort.Direction == SortDirection.Descending
                    ? ordered.ThenByDescending(e => SortKey(e, fieldName))
                    : ordered.ThenBy(e => SortKey(e, fieldName));
            }
        }

        return ordered?.ToList() ?? entries.ToList();
    }

    private static string SortKey(DocumentEntry e, string fieldName)
        => e.FieldValues.GetValueOrDefault(fieldName) ?? "";

    private static IReadOnlyList<string> BuildColumnList(ReportDefinition definition)
    {
        var cols = definition.Fields
            .OrderBy(f => f.Order)
            .Where(f => f.IsVisible)
            .Select(f => f.DisplayLabel ?? f.FieldName)
            .ToList();

        if (!cols.Contains("Document Name"))
            cols.Insert(0, "Document Name");

        return cols;
    }

    private IReadOnlyList<ReportRow> BuildRows(
        IReadOnlyList<DocumentEntry> entries,
        ReportDefinition definition,
        IReadOnlyList<string> columns)
    {
        var rows = new List<ReportRow>();
        var fieldMap = definition.Fields.ToDictionary(
            f => f.DisplayLabel ?? f.FieldName, f => f.FieldName);

        if (definition.Groupings.Count == 0)
        {
            foreach (var entry in entries)
                rows.Add(BuildDataRow(entry, definition, columns, fieldMap, null));
            return rows;
        }

        var groupField = definition.Groupings[0].FieldName;
        var groups = entries
            .GroupBy(e => e.FieldValues.GetValueOrDefault(groupField) ?? "(blank)")
            .OrderBy(g => g.Key);

        foreach (var group in groups)
        {
            rows.Add(new ReportRow
            {
                IsGroupHeader = true,
                GroupKey = group.Key,
                DocumentName = group.Key,
                GroupRowCount = group.Count()
            });

            foreach (var entry in group)
                rows.Add(BuildDataRow(entry, definition, columns, fieldMap, group.Key));
        }

        return rows;
    }

    private ReportRow BuildDataRow(
        DocumentEntry entry,
        ReportDefinition definition,
        IReadOnlyList<string> columns,
        Dictionary<string, string> fieldMap,
        string? groupKey)
    {
        var values = new Dictionary<string, string?> { ["Document Name"] = entry.Name };

        foreach (var col in columns.Skip(1))
        {
            var fieldName = fieldMap.TryGetValue(col, out var fn) ? fn : col;
            values[col] = entry.FieldValues.GetValueOrDefault(fieldName);
        }

        return new ReportRow
        {
            EntryId = entry.EntryId,
            DocumentName = entry.Name,
            Values = values,
            GroupKey = groupKey,
            WebClientUrl = _linkBuilder.BuildEntryUrl(entry.RepositoryId, entry.EntryId)
        };
    }

    private IReadOnlyList<EvidenceItem> BuildEvidence(
        IReadOnlyList<DocumentEntry> entries,
        ReportDefinition definition)
    {
        return entries.Take(50).Select(e => new EvidenceItem
        {
            EntryId = e.EntryId,
            DocumentName = e.Name,
            RepositoryId = e.RepositoryId,
            FieldValues = e.FieldValues,
            FolderPath = e.FolderPath,
            WebClientUrl = _linkBuilder.BuildEntryUrl(e.RepositoryId, e.EntryId)
        }).ToList();
    }
}
