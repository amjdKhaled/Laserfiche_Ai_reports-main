using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Application.AI;

public sealed class AIRequest
{
    public string SystemPrompt { get; init; } = "";
    public IReadOnlyList<AIMessage> ConversationHistory { get; init; } = Array.Empty<AIMessage>();
    public string UserMessage { get; init; } = "";
    public IReadOnlyList<AITool> AvailableTools { get; init; } = Array.Empty<AITool>();
    public GeneratedReport? CurrentReport { get; init; }
    public AnalyticsResult? Analytics { get; init; }
    public AIRequestMode Mode { get; init; } = AIRequestMode.Conversation;
}

public enum AIRequestMode
{
    Conversation = 0,
    ReportDefinitionGeneration = 1,
    ExecutiveSummary = 2,
    KeyFindings = 3
}

public sealed class AITool
{
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public Dictionary<string, string> Parameters { get; init; } = [];
}
