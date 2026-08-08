using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Reporting.Analytics;

public sealed class AnalyticsEngine : IAnalyticsEngine
{
    public AnalyticsResult Calculate(
        IReadOnlyList<DocumentEntry> entries,
        ReportDefinition definition)
    {
        if (entries.Count == 0)
            return new AnalyticsResult { TotalRecords = 0 };

        var result = new AnalyticsResult();
        var mutable = new AnalyticsResultBuilder { TotalRecords = entries.Count };

        var numericFields = definition.Fields
            .Where(f => IsNumericField(f.FieldName, entries))
            .Select(f => f.FieldName)
            .ToList();

        var dateFields = definition.Fields
            .Where(f => IsDateField(f.FieldName, entries))
            .Select(f => f.FieldName)
            .ToList();

        // Per-field aggregates
        foreach (var field in numericFields)
        {
            var values = entries
                .Select(e => ParseDecimal(e.FieldValues.GetValueOrDefault(field)))
                .Where(v => v.HasValue)
                .Select(v => v!.Value)
                .ToList();

            if (values.Count == 0) continue;

            mutable.Sums[field]     = values.Sum();
            mutable.Averages[field] = Math.Round(values.Average(), 2);
            mutable.Minimums[field] = values.Min();
            mutable.Maximums[field] = values.Max();
        }

        // Distributions (text / list fields)
        foreach (var fieldSel in definition.Fields)
        {
            var fieldName = fieldSel.FieldName;
            var dist = entries
                .GroupBy(e => e.FieldValues.GetValueOrDefault(fieldName) ?? "(blank)")
                .ToDictionary(g => g.Key, g => g.Count());
            if (dist.Count > 1)
                mutable.Distributions[fieldName] = dist;
        }

        // Grouping analytics
        if (definition.Groupings.Count > 0)
        {
            var groupField = definition.Groupings[0].FieldName;
            var groups = entries
                .GroupBy(e => e.FieldValues.GetValueOrDefault(groupField) ?? "(blank)")
                .ToList();

            var rank = 1;
            var groupAnalytics = groups
                .OrderByDescending(g => g.Count())
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var ga = new GroupAnalytics
                        {
                            GroupValue = g.Key,
                            RecordCount = g.Count(),
                            PercentageOfTotal = entries.Count > 0
                                ? Math.Round((decimal)g.Count() / entries.Count * 100, 1)
                                : 0,
                            Rank = rank++
                        };

                        foreach (var nf in numericFields)
                        {
                            var vals = g
                                .Select(e => ParseDecimal(e.FieldValues.GetValueOrDefault(nf)))
                                .Where(v => v.HasValue).Select(v => v!.Value).ToList();
                            if (vals.Count > 0)
                            {
                                ga.Sums[nf] = vals.Sum();
                                ga.Averages[nf] = Math.Round(vals.Average(), 2);
                            }
                        }
                        return ga;
                    });

            mutable.GroupResults = groupAnalytics;
        }

        // Outlier detection (values more than 2 standard deviations from mean)
        foreach (var field in numericFields)
        {
            var values = entries
                .Select(e => (Entry: e, Value: ParseDecimal(e.FieldValues.GetValueOrDefault(field))))
                .Where(x => x.Value.HasValue)
                .Select(x => (x.Entry, Value: x.Value!.Value))
                .ToList();

            if (values.Count < 3) continue;

            var mean = values.Average(x => (double)x.Value);
            var stdDev = Math.Sqrt(values.Average(x => Math.Pow((double)x.Value - mean, 2)));
            if (stdDev < 0.001) continue;

            var outliers = values
                .Where(x => Math.Abs((double)x.Value - mean) > 2 * stdDev)
                .Select(x => $"{x.Entry.Name} ({field}: {x.Value:N0})")
                .Take(5)
                .ToList();

            mutable.OutlierCandidates.AddRange(outliers);
        }

        // Narrative summaries
        mutable.NarrativeSummaries["overview"] =
            $"{entries.Count} records found" +
            (definition.Groupings.Count > 0
                ? $", grouped by {definition.Groupings[0].FieldName}"
                : "") +
            (definition.Filters.Count > 0
                ? $" with {definition.Filters.Count} filter(s) applied"
                : "") + ".";

        return mutable.Build();
    }

    private static bool IsNumericField(string fieldName, IReadOnlyList<DocumentEntry> entries)
    {
        var sample = entries.Take(5)
            .Select(e => e.FieldValues.GetValueOrDefault(fieldName))
            .Where(v => v != null)
            .FirstOrDefault();
        return sample != null && decimal.TryParse(sample, out _);
    }

    private static bool IsDateField(string fieldName, IReadOnlyList<DocumentEntry> entries)
    {
        var sample = entries.Take(5)
            .Select(e => e.FieldValues.GetValueOrDefault(fieldName))
            .Where(v => v != null)
            .FirstOrDefault();
        return sample != null && DateTimeOffset.TryParse(sample, out _) && !decimal.TryParse(sample, out _);
    }

    private static decimal? ParseDecimal(string? value)
        => decimal.TryParse(value, out var d) ? d : null;

    // Mutable builder to avoid init-only property limitations
    private sealed class AnalyticsResultBuilder
    {
        public int TotalRecords { get; set; }
        public Dictionary<string, decimal> Sums { get; } = [];
        public Dictionary<string, decimal> Averages { get; } = [];
        public Dictionary<string, decimal> Minimums { get; } = [];
        public Dictionary<string, decimal> Maximums { get; } = [];
        public Dictionary<string, int> Counts { get; } = [];
        public Dictionary<string, Dictionary<string, int>> Distributions { get; } = [];
        public Dictionary<string, GroupAnalytics> GroupResults { get; set; } = [];
        public List<string> OutlierCandidates { get; } = [];
        public Dictionary<string, string> NarrativeSummaries { get; } = [];

        public AnalyticsResult Build() => new()
        {
            TotalRecords = TotalRecords,
            Sums = Sums,
            Averages = Averages,
            Minimums = Minimums,
            Maximums = Maximums,
            Counts = Counts,
            Distributions = Distributions,
            GroupResults = GroupResults,
            OutlierCandidates = OutlierCandidates,
            NarrativeSummaries = NarrativeSummaries
        };
    }
}
