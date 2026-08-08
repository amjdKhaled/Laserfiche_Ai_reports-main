using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace LaserficheAIReporting.Laserfiche.Mock;

public sealed class MockLaserficheWebLinkBuilder : ILaserficheWebLinkBuilder
{
    private readonly LaserficheOptions _options;

    public MockLaserficheWebLinkBuilder(IOptions<LaserficheOptions> options)
        => _options = options.Value;

    public string? BuildEntryUrl(string repositoryId, string entryId)
    {
        // TODO: Implement after confirming the Laserfiche Web Client URL format
        // and the exact deep-link scheme used by the target environment.
        // The Web Client URL typically follows:
        //   {WebClientBaseUrl}/?repo={repositoryId}&docid={entryId}
        // but this must be verified against the real environment.

        if (string.IsNullOrWhiteSpace(_options.WebClientBaseUrl))
            return null;

        // Placeholder format — replace with verified URL scheme:
        return $"{_options.WebClientBaseUrl.TrimEnd('/')}/entry/{repositoryId}/{entryId}";
    }

    public string? BuildFolderUrl(string repositoryId, string folderId)
    {
        if (string.IsNullOrWhiteSpace(_options.WebClientBaseUrl))
            return null;

        return $"{_options.WebClientBaseUrl.TrimEnd('/')}/folder/{repositoryId}/{folderId}";
    }
}
