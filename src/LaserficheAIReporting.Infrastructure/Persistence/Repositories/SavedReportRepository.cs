using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LaserficheAIReporting.Infrastructure.Persistence.Repositories;

public sealed class SavedReportRepository : ISavedReportRepository
{
    private readonly AppDbContext _db;
    public SavedReportRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<SavedReport>> GetAllAsync(string? userId = null, CancellationToken ct = default)
    {
        var query = _db.SavedReports.AsNoTracking();
        if (userId is not null)
            query = query.Where(x => x.CreatedBy == userId);
        var entities = await query.OrderByDescending(x => x.ModifiedAt).ToListAsync(ct);
        return entities.Select(Map).ToList();
    }

    public async Task<SavedReport?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.SavedReports.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return entity is null ? null : Map(entity);
    }

    public async Task<SavedReport> SaveAsync(SavedReport report, CancellationToken ct = default)
    {
        var existing = await _db.SavedReports.FindAsync([report.Id], ct);
        if (existing is null)
        {
            var entity = MapToEntity(report);
            _db.SavedReports.Add(entity);
        }
        else
        {
            existing.Name = report.Name;
            existing.Description = report.Description;
            existing.RepositoryId = report.RepositoryId;
            existing.DefinitionJson = JsonSerializer.Serialize(report.Definition);
            existing.ModifiedAt = DateTimeOffset.UtcNow;
            existing.IsFavorite = report.IsFavorite;
            existing.Tags = report.Tags;
        }
        await _db.SaveChangesAsync(ct);
        return report;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.SavedReports.FindAsync([id], ct);
        if (entity is not null)
        {
            _db.SavedReports.Remove(entity);
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task IncrementRunCountAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.SavedReports.FindAsync([id], ct);
        if (entity is not null)
        {
            entity.RunCount++;
            entity.LastRunAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    private static SavedReport Map(SavedReportEntity e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Description = e.Description,
        RepositoryId = e.RepositoryId,
        Definition = JsonSerializer.Deserialize<ReportDefinition>(e.DefinitionJson) ?? new(),
        CreatedBy = e.CreatedBy,
        CreatedAt = e.CreatedAt,
        ModifiedAt = e.ModifiedAt,
        IsFavorite = e.IsFavorite,
        Tags = e.Tags,
        RunCount = e.RunCount,
        LastRunAt = e.LastRunAt
    };

    private static SavedReportEntity MapToEntity(SavedReport r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Description = r.Description,
        RepositoryId = r.RepositoryId,
        DefinitionJson = JsonSerializer.Serialize(r.Definition),
        CreatedBy = r.CreatedBy,
        CreatedAt = r.CreatedAt,
        ModifiedAt = r.ModifiedAt,
        IsFavorite = r.IsFavorite,
        Tags = r.Tags,
        RunCount = r.RunCount,
        LastRunAt = r.LastRunAt
    };
}
