using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public interface IAnalyticsEngine
{
    AnalyticsResult Calculate(
        IReadOnlyList<DocumentEntry> entries,
        ReportDefinition definition);
}
