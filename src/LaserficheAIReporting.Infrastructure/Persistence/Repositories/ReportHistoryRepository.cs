using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LaserficheAIReporting.Infrastructure.Persistence.Repositories;

public sealed class ReportHistoryRepository : IReportHistoryRepository
{
    private readonly AppDbContext _db;
    public ReportHistoryRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ReportExecutionHistory>> GetRecentAsync(
        int count = 50, string? userId = null, CancellationToken ct = default)
    {
        var query = _db.ReportHistory.AsNoTracking();
        if (userId is not null) query = query.Where(x => x.UserId == userId);
        var entities = await query.OrderByDescending(x => x.StartedAt).Take(count).ToListAsync(ct);
        return entities.Select(Map).ToList();
    }

    public async Task<ReportExecutionHistory?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var e = await _db.ReportHistory.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return e is null ? null : Map(e);
    }

    public async Task<ReportExecutionHistory> AddAsync(ReportExecutionHistory entry, CancellationToken ct = default)
    {
        var entity = MapToEntity(entry);
        _db.ReportHistory.Add(entity);
        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task UpdateAsync(ReportExecutionHistory entry, CancellationToken ct = default)
    {
        var entity = await _db.ReportHistory.FindAsync([entry.Id], ct);
        if (entity is null) return;
        entity.CompletedAt = entry.CompletedAt;
        entity.IsSuccess = entry.IsSuccess;
        entity.ErrorSummary = entry.ErrorSummary;
        entity.RecordCount = entry.RecordCount;
        entity.HasAIAnalysis = entry.HasAIAnalysis;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<int> GetRunCountAsync(Guid savedReportId, CancellationToken ct = default)
        => await _db.ReportHistory.CountAsync(x => x.SavedReportId == savedReportId, ct);

    private static ReportExecutionHistory Map(ReportExecutionHistoryEntity e) => new()
    {
        Id = e.Id,
        SavedReportId = e.SavedReportId,
        ReportName = e.ReportName,
        RepositoryId = e.RepositoryId,
        UserId = e.UserId,
        UserName = e.UserName,
        StartedAt = e.StartedAt,
        CompletedAt = e.CompletedAt,
        IsSuccess = e.IsSuccess,
        ErrorSummary = e.ErrorSummary,
        RecordCount = e.RecordCount,
        HasAIAnalysis = e.HasAIAnalysis,
        ReportDefinitionJson = e.ReportDefinitionJson
    };

    private static ReportExecutionHistoryEntity MapToEntity(ReportExecutionHistory h) => new()
    {
        Id = h.Id,
        SavedReportId = h.SavedReportId,
        ReportName = h.ReportName,
        RepositoryId = h.RepositoryId,
        UserId = h.UserId,
        UserName = h.UserName,
        StartedAt = h.StartedAt,
        CompletedAt = h.CompletedAt,
        IsSuccess = h.IsSuccess,
        ErrorSummary = h.ErrorSummary,
        RecordCount = h.RecordCount,
        HasAIAnalysis = h.HasAIAnalysis,
        ReportDefinitionJson = h.ReportDefinitionJson
    };
}
