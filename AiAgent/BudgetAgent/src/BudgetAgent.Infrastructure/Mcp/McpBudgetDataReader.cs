using System.Text.Json;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Domain.Models;
using CompanyManagement.Common.Exceptions;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;

namespace BudgetAgent.Infrastructure.Mcp;

public class McpBudgetDataReader(IMcpClientFactory clientFactory) : IBudgetDataReader
{
    public async Task<BudgetSnapshot> GetSnapshotAsync(int brandId, string userId, CancellationToken cancellationToken)
    {
        var text = await CallAsync(userId, "get_budget_snapshot", new Dictionary<string, object?> { ["brandId"] = brandId }, cancellationToken);

        try
        {
            return JsonSerializer.Deserialize<BudgetSnapshot>(text, JsonDefaults.Options)
                ?? throw new ServiceUnavailableException($"Empty snapshot for brand '{brandId}'.");
        }
        catch (JsonException ex)
        {
            throw new ServiceUnavailableException($"Unreadable snapshot for brand '{brandId}': {ex.Message}", ex);
        }
    }

    public async Task<IReadOnlyList<int>> ListActiveBrandIdsAsync(string userId, CancellationToken cancellationToken)
    {
        var text = await CallAsync(userId, "list_active_brands", new Dictionary<string, object?>(), cancellationToken);

        try
        {
            using var document = JsonDocument.Parse(text);
            return document.RootElement.GetProperty("brands")
                .EnumerateArray()
                .Select(b => b.GetProperty("brandId").GetInt32())
                .ToList();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            throw new ServiceUnavailableException($"Unreadable brand list: {ex.Message}", ex);
        }
    }

    private async Task<string> CallAsync(string userId, string tool, Dictionary<string, object?> args, CancellationToken cancellationToken)
    {
        try
        {
            await using var client = await clientFactory.CreateAsync(userId, cancellationToken);
            var result = await client.CallToolAsync(tool, args, cancellationToken: cancellationToken);
            var text = string.Join("\n", result.Content.OfType<TextContentBlock>().Select(c => c.Text));
            if (result.IsError == true)
            {
                throw new ServiceUnavailableException($"{tool} failed: {text}");
            }

            return text;
        }
        catch (Exception ex) when (ex is McpException or HttpRequestException or IOException
            || (ex is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new ServiceUnavailableException($"{tool} could not be called: {ex.Message}", ex);
        }
    }
}
