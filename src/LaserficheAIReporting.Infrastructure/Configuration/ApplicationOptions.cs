namespace LaserficheAIReporting.Infrastructure.Configuration;

public sealed class ApplicationOptions
{
    public const string SectionName = "Application";

    /// <summary>"Development" | "Production"</summary>
    public string Environment { get; set; } = "Development";

    public bool IsDevelopment => Environment.Equals("Development", StringComparison.OrdinalIgnoreCase);

    /// <summary>Maximum records a single report query may return.</summary>
    public int MaxReportRecords { get; set; } = 5000;

    /// <summary>Report execution history retention in days.</summary>
    public int HistoryRetentionDays { get; set; } = 90;
}
