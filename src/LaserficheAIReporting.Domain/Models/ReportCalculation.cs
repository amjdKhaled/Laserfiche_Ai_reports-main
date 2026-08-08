namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportCalculation
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Label { get; set; } = "";
    public CalculationType Type { get; set; }
    public string FieldId { get; init; } = "";
    public string FieldName { get; init; } = "";
}

public enum CalculationType
{
    Count = 0,
    Sum = 1,
    Average = 2,
    Minimum = 3,
    Maximum = 4,
    CountDistinct = 5,
    Percentage = 6
}
