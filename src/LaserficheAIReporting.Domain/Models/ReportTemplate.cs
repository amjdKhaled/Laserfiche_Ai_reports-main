namespace LaserficheAIReporting.Domain.Models;

public sealed class ReportTemplate
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Category { get; set; } = "";
    public bool IsSystemTemplate { get; init; }
    public ReportDefinition BaseDefinition { get; set; } = new();
    public string? IconClass { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public string? CreatedBy { get; init; }
}
