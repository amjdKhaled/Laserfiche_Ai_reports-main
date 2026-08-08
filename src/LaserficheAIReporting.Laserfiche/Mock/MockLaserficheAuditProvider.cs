using LaserficheAIReporting.Application.Interfaces;
using LaserficheAIReporting.Domain.Models;
using Microsoft.Extensions.Logging;

namespace LaserficheAIReporting.Laserfiche.Mock;

/// <summary>
/// Phase 1 mock audit provider.  Returns realistic synthetic audit events.
///
/// TODO: Replace with RealLaserficheAuditProvider once the Laserfiche Audit Trail
/// API endpoint and authentication details have been confirmed.
/// Do NOT invent Audit Trail API endpoints — keep this mock until the real
/// environment information is available.
/// </summary>
public sealed class MockLaserficheAuditProvider : ILaserficheAuditProvider
{
    private readonly ILogger<MockLaserficheAuditProvider> _logger;
    private static readonly Random _rng = new(42);

    private static readonly string[] _users =
        ["jsmith", "mbrown", "lwilson", "aproctor", "klee", "rjones", "tthomas"];

    private static readonly string[] _eventTypes =
    [
        AuditEventTypes.DocumentAccess,
        AuditEventTypes.DocumentModified,
        AuditEventTypes.DocumentExported,
        AuditEventTypes.DocumentDeleted,
        AuditEventTypes.MetadataChanged,
        AuditEventTypes.VersionCreated,
        AuditEventTypes.DocumentPrinted,
        AuditEventTypes.UserLogin
    ];

    public MockLaserficheAuditProvider(ILogger<MockLaserficheAuditProvider> logger)
        => _logger = logger;

    public Task<bool> IsAvailableAsync(string repositoryId, CancellationToken cancellationToken = default)
        => Task.FromResult(true);

    public Task<AuditQueryResult> QueryEventsAsync(
        AuditQueryDefinition query,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("MockAuditProvider: querying events for repo '{Repo}'", query.RepositoryId);

        var events = GenerateEvents(query);

        return Task.FromResult(new AuditQueryResult
        {
            Success = true,
            Events = events,
            TotalCount = events.Count,
            IsTruncated = false
        });
    }

    private static IReadOnlyList<AuditEvent> GenerateEvents(AuditQueryDefinition query)
    {
        var from = query.FromDate ?? DateTimeOffset.UtcNow.AddDays(-30);
        var to = query.ToDate ?? DateTimeOffset.UtcNow;
        var max = query.MaxResults ?? 200;

        var events = new List<AuditEvent>();
        var docIds = Enumerable.Range(1001, 50).Select(i => i.ToString()).ToArray();
        var docNames = new[]
        {
            "Contract-2024-001", "Contract-2024-002", "TR-2024-100",
            "PR-2024-055", "Correspondence-HR-001", "Contract-2024-003",
            "TR-2024-101", "Contract-2024-004", "PR-2024-056"
        };

        int count = Math.Min(max, 80);
        for (int i = 0; i < count; i++)
        {
            var eventType = SelectEventType(query.EventTypes);
            var user = _users[_rng.Next(_users.Length)];
            var docIdx = _rng.Next(docIds.Length);

            events.Add(new AuditEvent
            {
                EventId = Guid.NewGuid().ToString(),
                EventType = eventType,
                RepositoryId = query.RepositoryId,
                EntryId = docIds[docIdx],
                DocumentName = docNames[docIdx % docNames.Length],
                FolderPath = "/Finance/Contracts",
                UserId = user,
                UserName = user,
                OccurredAt = RandomDate(from, to),
                WasSuccessful = _rng.NextDouble() > 0.05,
                Details = new Dictionary<string, string?>
                {
                    ["Action"] = eventType,
                    ["IPAddress"] = $"192.168.1.{_rng.Next(2, 200)}"
                }
            });
        }

        return events.OrderByDescending(e => e.OccurredAt).ToList();
    }

    private static string SelectEventType(IReadOnlyList<string> filter)
    {
        var pool = filter.Count > 0 ? filter : _eventTypes;
        return pool[_rng.Next(pool.Count)];
    }

    private static DateTimeOffset RandomDate(DateTimeOffset from, DateTimeOffset to)
    {
        var range = (to - from).TotalSeconds;
        return from.AddSeconds(_rng.NextDouble() * range);
    }
}
