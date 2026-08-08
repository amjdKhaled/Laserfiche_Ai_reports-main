using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public interface IReportHistoryRepository
{
    Task<IReadOnlyList<ReportExecutionHistory>> GetRecentAsync(int count = 50, string? userId = null, CancellationToken ct = default);
    Task<ReportExecutionHistory?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ReportExecutionHistory> AddAsync(ReportExecutionHistory entry, CancellationToken ct = default);
    Task UpdateAsync(ReportExecutionHistory entry, CancellationToken ct = default);
    Task<int> GetRunCountAsync(Guid savedReportId, CancellationToken ct = default);
}
