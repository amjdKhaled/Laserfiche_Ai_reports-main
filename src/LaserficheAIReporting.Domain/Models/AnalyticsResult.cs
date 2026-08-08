namespace LaserficheAIReporting.Domain.Models;

public sealed class AnalyticsResult
{
    public int TotalRecords { get; init; }
    public Dictionary<string, decimal> Sums { get; init; } = [];
    public Dictionary<string, decimal> Averages { get; init; } = [];
    public Dictionary<string, decimal> Minimums { get; init; } = [];
    public Dictionary<string, decimal> Maximums { get; init; } = [];
    public Dictionary<string, int> Counts { get; init; } = [];
    public Dictionary<string, Dictionary<string, int>> Distributions { get; init; } = [];
    public Dictionary<string, GroupAnalytics> GroupResults { get; init; } = [];
    public IReadOnlyList<TrendPoint> Trends { get; init; } = Array.Empty<TrendPoint>();
    public IReadOnlyList<string> OutlierCandidates { get; init; } = Array.Empty<string>();
    public Dictionary<string, string> NarrativeSummaries { get; init; } = [];
}

public sealed class GroupAnalytics
{
    public string GroupValue { get; init; } = "";
    public int RecordCount { get; init; }
    public Dictionary<string, decimal> Sums { get; init; } = [];
    public Dictionary<string, decimal> Averages { get; init; } = [];
    public decimal? PercentageOfTotal { get; init; }
    public int? Rank { get; init; }
}

public sealed class TrendPoint
{
    public string Label { get; init; } = "";
    public decimal Value { get; init; }
    public DateTimeOffset? Date { get; init; }
}
