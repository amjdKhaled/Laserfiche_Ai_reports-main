namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportGrouping
{
    public string FieldId { get; init; } = "";
    public string FieldName { get; init; } = "";
    public int Order { get; set; }
    public bool ShowSubtotals { get; set; } = true;
}
