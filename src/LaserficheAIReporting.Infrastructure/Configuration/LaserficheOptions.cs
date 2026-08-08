namespace LaserficheAIReporting.Infrastructure.Configuration;

public sealed class LaserficheOptions
{
    public const string SectionName = "Laserfiche";

    /// <summary>Base URL of the Laserfiche Repository API V2 (e.g. https://server/LFRepositoryAPI).</summary>
    public string ApiBaseUrl { get; set; } = "";

    /// <summary>Base URL of Laserfiche Web Client (e.g. https://server/laserfiche).</summary>
    public string WebClientBaseUrl { get; set; } = "";

    /// <summary>Authentication mode — placeholder for future implementation.</summary>
    public string AuthenticationMode { get; set; } = "Mock";

    /// <summary>When true, mock providers are used instead of the real Laserfiche API.</summary>
    public bool UseMockProvider { get; set; } = true;

    /// <summary>Default repository to use in mock/dev mode.</summary>
    public string DefaultMockRepositoryId { get; set; } = "TestEmployee";
}
