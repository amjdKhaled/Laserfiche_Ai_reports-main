using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.Interfaces;

public interface ILaserficheAuditProvider
{
    Task<AuditQueryResult> QueryEventsAsync(
        AuditQueryDefinition query,
        CancellationToken cancellationToken = default);

    Task<bool> IsAvailableAsync(
        string repositoryId,
        CancellationToken cancellationToken = default);
}
