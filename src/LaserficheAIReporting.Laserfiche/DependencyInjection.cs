using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Laserfiche.Mock;
using Microsoft.Extensions.DependencyInjection;

namespace LaserficheAIReporting.Laserfiche;

public static class DependencyInjection
{
    public static IServiceCollection AddLaserficheMockProviders(this IServiceCollection services)
    {
        services.AddScoped<ILaserficheRepositoryProvider, MockLaserficheRepositoryProvider>();
        services.AddScoped<ILaserficheAuditProvider, MockLaserficheAuditProvider>();
        services.AddScoped<ILaserficheAuthenticationService, MockLaserficheAuthenticationService>();
        services.AddScoped<IRepositoryContextAccessor, MockRepositoryContextAccessor>();
        services.AddScoped<ILaserficheWebLinkBuilder, MockLaserficheWebLinkBuilder>();
        return services;
    }

    // TODO: AddLaserficheRealProviders — implement after confirming:
    //   - Repository API V2 base URL
    //   - Authentication mechanism
    //   - Web Client base URL
}
