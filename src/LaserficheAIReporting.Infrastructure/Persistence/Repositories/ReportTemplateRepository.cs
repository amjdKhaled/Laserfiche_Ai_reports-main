using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LaserficheAIReporting.Infrastructure.Persistence.Repositories;

public sealed class ReportTemplateRepository : IReportTemplateRepository
{
    private readonly AppDbContext _db;
    public ReportTemplateRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ReportTemplate>> GetAllAsync(CancellationToken ct = default)
    {
        var entities = await _db.ReportTemplates.AsNoTracking()
            .OrderBy(x => x.IsSystemTemplate).ThenBy(x => x.Name).ToListAsync(ct);
        return entities.Select(Map).ToList();
    }

    public async Task<ReportTemplate?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var e = await _db.ReportTemplates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return e is null ? null : Map(e);
    }

    public async Task<ReportTemplate> SaveAsync(ReportTemplate template, CancellationToken ct = default)
    {
        var existing = await _db.ReportTemplates.FindAsync([template.Id], ct);
        if (existing is null)
            _db.ReportTemplates.Add(MapToEntity(template));
        else
        {
            existing.Name = template.Name;
            existing.Description = template.Description;
            existing.Category = template.Category;
            existing.BaseDefinitionJson = JsonSerializer.Serialize(template.BaseDefinition);
            existing.IconClass = template.IconClass;
        }
        await _db.SaveChangesAsync(ct);
        return template;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _db.ReportTemplates.FindAsync([id], ct);
        if (entity is not null) { _db.ReportTemplates.Remove(entity); await _db.SaveChangesAsync(ct); }
    }

    private static ReportTemplate Map(ReportTemplateEntity e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Description = e.Description,
        Category = e.Category,
        IsSystemTemplate = e.IsSystemTemplate,
        BaseDefinition = JsonSerializer.Deserialize<ReportDefinition>(e.BaseDefinitionJson) ?? new(),
        IconClass = e.IconClass,
        CreatedAt = e.CreatedAt,
        CreatedBy = e.CreatedBy
    };

    private static ReportTemplateEntity MapToEntity(ReportTemplate t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Description = t.Description,
        Category = t.Category,
        IsSystemTemplate = t.IsSystemTemplate,
        BaseDefinitionJson = JsonSerializer.Serialize(t.BaseDefinition),
        IconClass = t.IconClass,
        CreatedAt = t.CreatedAt,
        CreatedBy = t.CreatedBy
    };
}
