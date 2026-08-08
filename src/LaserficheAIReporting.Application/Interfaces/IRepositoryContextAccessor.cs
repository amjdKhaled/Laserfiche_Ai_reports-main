namespace LaserficheAIReporting.Application.Interfaces;

public interface IRepositoryContextAccessor
{
    /// <summary>
    /// Returns the current repository ID resolved from the authenticated
    /// Laserfiche context.  Never trust a raw value from the browser without
    /// server-side validation.
    /// </summary>
    string? GetCurrentRepositoryId();

    /// <summary>
    /// Sets the repository context (used only in Mock/Development mode).
    /// </summary>
    void SetRepositoryId(string repositoryId);
}
