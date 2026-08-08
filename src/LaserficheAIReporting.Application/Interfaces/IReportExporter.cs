using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public sealed class ExportResult
{
    public bool Success { get; init; }
    public string? ErrorMessage { get; init; }
    public byte[]? Content { get; init; }
    public string ContentType { get; init; } = "";
    public string FileName { get; init; } = "";
    public ExportFormat Format { get; init; }
}

public enum ExportFormat
{
    Pdf = 0,
    Excel = 1,
    Csv = 2,
    Word = 3
}

public interface IReportExporter
{
    ExportFormat Format { get; }

    Task<ExportResult> ExportAsync(
        GeneratedReport report,
        CancellationToken cancellationToken = default);
}
