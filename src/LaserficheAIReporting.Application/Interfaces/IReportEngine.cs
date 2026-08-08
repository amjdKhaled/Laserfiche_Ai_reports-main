using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public interface IReportEngine
{
    Task<GeneratedReport> GenerateAsync(
        ReportDefinition definition,
        LaserficheUserContext userContext,
        CancellationToken cancellationToken = default);
}
