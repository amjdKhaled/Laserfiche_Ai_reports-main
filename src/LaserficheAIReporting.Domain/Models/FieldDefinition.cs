namespace LaserficheAIReporting.Domain.Models;

public sealed class FieldDefinition
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public FieldDataType DataType { get; init; }
    public bool IsMultiValue { get; init; }
    public bool IsRequired { get; init; }
    public IReadOnlyList<string> AllowedValues { get; init; } = Array.Empty<string>();
    public string? Description { get; init; }
}
