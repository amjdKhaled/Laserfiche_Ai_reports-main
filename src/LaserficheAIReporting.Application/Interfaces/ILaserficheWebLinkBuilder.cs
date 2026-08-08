namespace LaserficheAIReporting.Application.Interfaces;

public interface ILaserficheWebLinkBuilder
{
    /// <summary>
    /// Builds a URL to open a specific entry in Laserfiche Web Client.
    /// Returns null when the Web Client base URL is not configured or
    /// the URL format is not known for this environment.
    /// </summary>
    string? BuildEntryUrl(string repositoryId, string entryId);

    /// <summary>
    /// Builds a URL to open a folder in Laserfiche Web Client.
    /// </summary>
    string? BuildFolderUrl(string repositoryId, string folderId);
}
