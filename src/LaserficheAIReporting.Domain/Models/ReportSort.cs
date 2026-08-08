namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportSort
{
    public string FieldId { get; init; } = "";
    public string FieldName { get; init; } = "";
    public SortDirection Direction { get; set; } = SortDirection.Ascending;
    public int Order { get; set; }
}

public enum SortDirection
{
    Ascending = 0,
    Descending = 1
}
