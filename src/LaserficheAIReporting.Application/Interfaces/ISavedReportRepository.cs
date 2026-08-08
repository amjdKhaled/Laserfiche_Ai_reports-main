using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public interface ISavedReportRepository
{
    Task<IReadOnlyList<SavedReport>> GetAllAsync(string? userId = null, CancellationToken ct = default);
    Task<SavedReport?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SavedReport> SaveAsync(SavedReport report, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task IncrementRunCountAsync(Guid id, CancellationToken ct = default);
}
