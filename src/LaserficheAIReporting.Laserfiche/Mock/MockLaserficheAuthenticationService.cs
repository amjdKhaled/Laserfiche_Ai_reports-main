using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace LaserficheAIReporting.Laserfiche.Mock;

/// <summary>
/// Phase 1 mock authentication — returns a hardcoded development user.
///
/// TODO: Replace with real Laserfiche SSO/authentication implementation once
/// the authentication mechanism configured on the target Laserfiche environment
/// has been confirmed.  Possible mechanisms include:
///   - Windows Integrated Authentication (NTLM / Kerberos)
///   - Forms-based auth token passed via header or cookie
///   - OpenID Connect / OAuth2 integration with Laserfiche Identity Server
///
/// The interface contract must be preserved; only this implementation changes.
/// </summary>
public sealed class MockLaserficheAuthenticationService : ILaserficheAuthenticationService
{
    private readonly IRepositoryContextAccessor _repositoryContext;
    private readonly ILogger<MockLaserficheAuthenticationService> _logger;

    public MockLaserficheAuthenticationService(
        IRepositoryContextAccessor repositoryContext,
        ILogger<MockLaserficheAuthenticationService> logger)
    {
        _repositoryContext = repositoryContext;
        _logger = logger;
    }

    public Task<LaserficheUserContext?> GetCurrentUserAsync(
        HttpContext context,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("MockAuthenticationService: returning development user");

        var repositoryId = _repositoryContext.GetCurrentRepositoryId() ?? "TestEmployee";

        var user = new LaserficheUserContext
        {
            UserId = "dev-user-001",
            UserName = "dev.user",
            DisplayName = "Development User",
            Email = "dev.user@example.com",
            RepositoryId = repositoryId,
            Roles = new[] { "ReportViewer", "ReportCreator" },
            IsAuthenticated = true,
            AuthenticatedAt = DateTimeOffset.UtcNow
        };

        return Task.FromResult<LaserficheUserContext?>(user);
    }

    public Task<bool> IsAuthenticatedAsync(
        HttpContext context,
        CancellationToken cancellationToken = default)
        => Task.FromResult(true); // Always authenticated in mock mode
}
