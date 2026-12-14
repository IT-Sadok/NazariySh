using System.Collections.Concurrent;
using System.Text.Json;
using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Models.Audit;
using BudgetAgent.Infrastructure.Options;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Infrastructure.Audit;

internal sealed class AuditLog(IOptions<AuditOptions> options, ITimeProvider clock, ILogger<AuditLog> logger) : IAuditLog
{
    private const int MaxEventsInMemory = 20_000;

    private readonly ConcurrentQueue<AuditEvent> _events = new();
    private readonly Lock _fileLock = new();
    private readonly ConcurrentDictionary<string, string> _runOwners = new();

    public void StartRun(string runId, string userId, object? data = null)
    {
        _runOwners[runId] = userId;
        Write(runId, AuditEventType.RunStarted, data);
    }

    public void Write(string runId, AuditEventType type, object? data = null)
    {
        var auditEvent = new AuditEvent($"evt-{Guid.NewGuid():N}"[..16], runId, clock.UtcNow, type, data);
        _events.Enqueue(auditEvent);
        while (_events.Count > MaxEventsInMemory && _events.TryDequeue(out _))
        {
        }

        AppendToFile(auditEvent);
    }

    public string? GetRunOwner(string runId)
    {
        return _runOwners.TryGetValue(runId, out var owner) ? owner : null;
    }

    public IReadOnlyList<AuditEvent> GetRun(string runId)
    {
        return _events.Where(e => e.RunId == runId).ToList();
    }

    public IReadOnlyList<AuditEvent> Recent(int limit, string? ownerId = null)
    {
        return _events.Reverse()
            .Where(e => ownerId is null || GetRunOwner(e.RunId) == ownerId)
            .Take(limit)
            .ToList();
    }

    private void AppendToFile(AuditEvent auditEvent)
    {
        var directory = options.Value.Directory;
        if (string.IsNullOrWhiteSpace(directory))
        {
            return;
        }

        try
        {
            var line = JsonSerializer.Serialize(auditEvent, JsonDefaults.Options);
            var path = Path.Combine(directory, $"audit-{auditEvent.At:yyyyMMdd}.jsonl");
            lock (_fileLock)
            {
                Directory.CreateDirectory(directory);
                File.AppendAllText(path, line + Environment.NewLine);
            }
        }
        catch (IOException ex)
        {
            logger.LogWarning(ex, "Could not write audit event {EventId} to file", auditEvent.Id);
        }
    }
}
