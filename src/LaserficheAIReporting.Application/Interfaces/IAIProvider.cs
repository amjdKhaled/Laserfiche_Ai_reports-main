using LaserficheAIReporting.Application.AI;

namespace LaserficheAIReporting.Application.Interfaces;

public interface IAIProvider
{
    Task<AIResponse> GenerateAsync(
        AIRequest request,
        CancellationToken cancellationToken = default);

    bool IsAvailable { get; }
    string ProviderName { get; }
}
