namespace LaserficheAIReporting.Infrastructure.Configuration;

public sealed class AIOptions
{
    public const string SectionName = "AI";

    /// <summary>"Mock" | "OpenAI" | "AzureOpenAI" | "Ollama"</summary>
    public string Provider { get; set; } = "Mock";

    public string Model { get; set; } = "";

    /// <summary>Base URL for OpenAI-compatible APIs (Azure, Ollama, LM Studio, etc.).</summary>
    public string? ApiBaseUrl { get; set; }

    // API key — set via environment variable or user-secrets, never appsettings.json
    public string? ApiKey { get; set; }

    public int MaxTokens { get; set; } = 4000;
    public double Temperature { get; set; } = 0.3;
}
