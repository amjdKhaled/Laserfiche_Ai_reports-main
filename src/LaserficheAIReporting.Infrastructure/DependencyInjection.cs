using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Infrastructure.Configuration;
using LaserficheAIReporting.Infrastructure.Persistence;
using LaserficheAIReporting.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LaserficheAIReporting.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuration
        services.Configure<LaserficheOptions>(configuration.GetSection(LaserficheOptions.SectionName));
        services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));
        services.Configure<ApplicationOptions>(configuration.GetSection(ApplicationOptions.SectionName));

        // Application database — SQLite for development, can be swapped to SQL Server for production
        var connectionString = configuration.GetConnectionString("AppDatabase")
            ?? "Data Source=LaserficheAIReporting.db";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        // Repositories
        services.AddScoped<ISavedReportRepository, SavedReportRepository>();
        services.AddScoped<IReportHistoryRepository, ReportHistoryRepository>();
        services.AddScoped<IReportTemplateRepository, ReportTemplateRepository>();

        return services;
    }

    /// <summary>
    /// Ensures the application database exists and runs any pending EF Core migrations.
    /// Call during startup before handling requests.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
    }
}
