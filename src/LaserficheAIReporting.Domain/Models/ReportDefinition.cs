namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportDefinition
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string RepositoryId { get; set; } = "";
    public string? TemplateId { get; set; }
    public string? TemplateName { get; set; }
    public ReportType ReportType { get; set; } = ReportType.Metadata;
    public List<ReportFieldSelection> Fields { get; set; } = [];
    public List<ReportFilter> Filters { get; set; } = [];
    public List<ReportGrouping> Groupings { get; set; } = [];
    public List<ReportSort> Sorting { get; set; } = [];
    public List<ReportCalculation> Calculations { get; set; } = [];
    public int? MaxRecords { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ModifiedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? CreatedBy { get; set; }
}

public enum ReportType
{
    Metadata = 0,
    Audit = 1,
    Combined = 2
}
