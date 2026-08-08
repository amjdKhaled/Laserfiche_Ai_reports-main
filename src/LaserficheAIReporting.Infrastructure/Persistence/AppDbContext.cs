using LaserficheAIReporting.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LaserficheAIReporting.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<SavedReportEntity> SavedReports => Set<SavedReportEntity>();
    public DbSet<ReportExecutionHistoryEntity> ReportHistory => Set<ReportExecutionHistoryEntity>();
    public DbSet<ReportTemplateEntity> ReportTemplates => Set<ReportTemplateEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SavedReportEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.RepositoryId).HasMaxLength(100).IsRequired();
            e.Property(x => x.DefinitionJson).IsRequired();
        });

        modelBuilder.Entity<ReportExecutionHistoryEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.ReportName).HasMaxLength(200).IsRequired();
            e.Property(x => x.RepositoryId).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.StartedAt);
            e.HasIndex(x => x.UserId);
        });

        modelBuilder.Entity<ReportTemplateEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.HasIndex(x => x.IsSystemTemplate);
        });
    }
}

// ── Persistence entities (flattened for EF Core) ──────────────────────────────

public sealed class SavedReportEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string RepositoryId { get; set; } = "";
    public string DefinitionJson { get; set; } = "";
    public string? CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset ModifiedAt { get; set; }
    public bool IsFavorite { get; set; }
    public string? Tags { get; set; }
    public int RunCount { get; set; }
    public DateTimeOffset? LastRunAt { get; set; }
}

public sealed class ReportExecutionHistoryEntity
{
    public Guid Id { get; set; }
    public Guid? SavedReportId { get; set; }
    public string ReportName { get; set; } = "";
    public string RepositoryId { get; set; } = "";
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorSummary { get; set; }
    public int RecordCount { get; set; }
    public bool HasAIAnalysis { get; set; }
    public string? ReportDefinitionJson { get; set; }
}

public sealed class ReportTemplateEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Category { get; set; } = "";
    public bool IsSystemTemplate { get; set; }
    public string BaseDefinitionJson { get; set; } = "";
    public string? IconClass { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
}
