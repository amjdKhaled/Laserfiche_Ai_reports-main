namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportFilter
{
    public string FieldId { get; init; } = "";
    public string FieldName { get; init; } = "";
    public FieldDataType FieldDataType { get; init; }
    public FilterOperator Operator { get; set; }
    public string? Value { get; set; }
    public string? ValueEnd { get; set; }   // for Between operator
    public List<string> Values { get; set; } = [];  // for In / NotIn
}
