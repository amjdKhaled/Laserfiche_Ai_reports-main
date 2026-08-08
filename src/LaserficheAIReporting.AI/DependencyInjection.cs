using LaserficheAIReporting.AI.Mock;
using LaserficheAIReporting.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace LaserficheAIReporting.AI;

public static class DependencyInjection
{
    public static IServiceCollection AddAIMockProvider(this IServiceCollection services)
    {
        services.AddScoped<IAIProvider, MockAIProvider>();
        return services;
    }

    // TODO: AddAIOpenAIProvider, AddAIAzureOpenAIProvider, AddAIOllamaProvider
    // Implement after real AI endpoint details and credentials are available.
    // Switch by reading AI:Provider from configuration.
}
