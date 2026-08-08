using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public interface IReportTemplateRepository
{
    Task<IReadOnlyList<ReportTemplate>> GetAllAsync(CancellationToken ct = default);
    Task<ReportTemplate?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ReportTemplate> SaveAsync(ReportTemplate template, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
