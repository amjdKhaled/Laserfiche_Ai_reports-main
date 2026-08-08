using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace LaserficheAIReporting.Laserfiche.Mock;

/// <summary>
/// Development-only repository context accessor.
/// In production this will be replaced with a real implementation
/// that reads the repository context from the authenticated Laserfiche session.
/// </summary>
public sealed class MockRepositoryContextAccessor : IRepositoryContextAccessor
{
    private readonly LaserficheOptions _options;
    private string? _currentRepositoryId;

    public MockRepositoryContextAccessor(IOptions<LaserficheOptions> options)
    {
        _options = options.Value;
        _currentRepositoryId = _options.DefaultMockRepositoryId;
    }

    public string? GetCurrentRepositoryId() => _currentRepositoryId;

    public void SetRepositoryId(string repositoryId)
    {
        if (string.IsNullOrWhiteSpace(repositoryId))
            throw new ArgumentException("Repository ID cannot be empty.", nameof(repositoryId));
        _currentRepositoryId = repositoryId;
    }
}
