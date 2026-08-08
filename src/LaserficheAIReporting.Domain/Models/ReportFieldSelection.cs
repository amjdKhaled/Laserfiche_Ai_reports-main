namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportFieldSelection
{
    public string FieldId { get; init; } = "";
    public string FieldName { get; init; } = "";
    public string? DisplayLabel { get; set; }
    public int Order { get; set; }
    public bool IsVisible { get; set; } = true;
    public int? ColumnWidth { get; set; }
}
