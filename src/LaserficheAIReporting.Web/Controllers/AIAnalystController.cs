using LaserficheAIReporting.Application.AI;
using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LaserficheAIReporting.Web.Controllers;

[Route("api/ai")]
[ApiController]
public class AIAnalystController : ControllerBase
{
    private readonly IAIProvider _aiProvider;
    private readonly IAnalyticsEngine _analyticsEngine;
    private readonly ILaserficheAuthenticationService _auth;

    public AIAnalystController(
        IAIProvider aiProvider,
        IAnalyticsEngine analyticsEngine,
        ILaserficheAuthenticationService auth)
    {
        _aiProvider = aiProvider;
        _analyticsEngine = analyticsEngine;
        _auth = auth;
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] AIChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request?.Message))
            return BadRequest(new { error = "Message is required." });

        var user = await _auth.GetCurrentUserAsync(HttpContext, ct);
        if (user is null) return Unauthorized();

        // Load the current report from session
        GeneratedReport? report = null;
        var reportJson = HttpContext.Session.GetString("CurrentReport");
        if (!string.IsNullOrEmpty(reportJson))
            report = JsonSerializer.Deserialize<GeneratedReport>(reportJson);

        // Build conversation history from request
        var history = request.History?.Select(m => new AIMessage
        {
            Role = m.Role,
            Content = m.Content
        }).ToList() ?? new List<AIMessage>();

        var aiRequest = new AIRequest
        {
            Mode = AIRequestMode.Conversation,
            UserMessage = request.Message,
            ConversationHistory = history,
            CurrentReport = report,
            Analytics = report?.Analytics,
            SystemPrompt = BuildSystemPrompt(report)
        };

        var response = await _aiProvider.GenerateAsync(aiRequest, ct);

        if (!response.Success)
            return StatusCode(500, new { error = response.ErrorMessage ?? "AI is temporarily unavailable." });

        return Ok(new
        {
            content = response.Content,
            evidence = response.Evidence,
            hasEvidence = response.Evidence.Count > 0
        });
    }

    [HttpPost("summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        var reportJson = HttpContext.Session.GetString("CurrentReport");
        if (string.IsNullOrEmpty(reportJson))
            return BadRequest(new { error = "No report is currently loaded." });

        var report = JsonSerializer.Deserialize<GeneratedReport>(reportJson);
        if (report is null) return BadRequest(new { error = "Report could not be loaded." });

        var aiRequest = new AIRequest
        {
            Mode = AIRequestMode.ExecutiveSummary,
            CurrentReport = report,
            Analytics = report.Analytics,
            SystemPrompt = "Generate a professional executive summary for this Laserfiche report.",
            UserMessage = "Generate an executive summary."
        };

        var response = await _aiProvider.GenerateAsync(aiRequest, ct);

        return Ok(new
        {
            summary = response.ExecutiveSummary ?? response.Content,
            keyFindings = response.KeyFindings,
            recommendations = response.Recommendations
        });
    }

    private static string BuildSystemPrompt(GeneratedReport? report)
    {
        if (report is null)
            return "You are an AI analyst for Laserfiche AI Report Studio. No report is currently loaded.";

        return $"You are an AI analyst for Laserfiche AI Report Studio. " +
               $"The current report is '{report.Definition.Name}' from repository '{report.Definition.RepositoryId}'. " +
               $"It contains {report.TotalRecords} records from the {report.Definition.TemplateName} template. " +
               $"Only answer questions based on this report data. " +
               $"If the data does not support an answer, say so clearly. Do not hallucinate.";
    }
}

public sealed class AIChatRequest
{
    public string? Message { get; set; }
    public List<AIChatMessage>? History { get; set; }
}

public sealed class AIChatMessage
{
    public string Role { get; set; } = "";
    public string Content { get; set; } = "";
}
