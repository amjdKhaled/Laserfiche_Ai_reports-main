using LaserficheAIReporting.Domain.Models;
using Microsoft.AspNetCore.Http;

namespace LaserficheAIReporting.Application.Interfaces;

public interface ILaserficheAuthenticationService
{
    Task<LaserficheUserContext?> GetCurrentUserAsync(
        HttpContext context,
        CancellationToken cancellationToken = default);

    Task<bool> IsAuthenticatedAsync(
        HttpContext context,
        CancellationToken cancellationToken = default);
}
