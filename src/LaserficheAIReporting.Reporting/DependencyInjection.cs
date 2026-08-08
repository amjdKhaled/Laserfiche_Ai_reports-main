using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Application.Services;
using LaserficheAIReporting.Reporting.Analytics;
using LaserficheAIReporting.Reporting.Engine;
using Microsoft.Extensions.DependencyInjection;

namespace LaserficheAIReporting.Reporting;

public static class DependencyInjection
{
    public static IServiceCollection AddReporting(this IServiceCollection services)
    {
        services.AddScoped<IReportEngine, ReportEngine>();
        services.AddScoped<IAnalyticsEngine, AnalyticsEngine>();
        services.AddScoped<ReportBuilderService>();
        services.AddScoped<AIReportBuilderService>();
        return services;
    }
}
