using System.Text.Json;
using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Common;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent;

public class ToolCallExtractor : IToolCallExtractor
{
    private const string UnknownToolName = "unknown";
    private const string NoArguments = "{}";

    public IReadOnlyList<ToolCallRecord> Extract(IEnumerable<ChatMessage> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);

        var calls = new Dictionary<string, FunctionCallContent>();
        var records = new List<ToolCallRecord>();

        foreach (var content in messages.SelectMany(m => m.Contents))
        {
            switch (content)
            {
                case FunctionCallContent call:
                    calls[call.CallId] = call;
                    break;
                case FunctionResultContent result:
                    calls.TryGetValue(result.CallId, out var matching);
                    var resultText = ResultText(result.Result);
                    records.Add(new ToolCallRecord(
                        result.CallId,
                        matching?.Name ?? UnknownToolName,
                        matching?.Arguments is null ? NoArguments : JsonSerializer.Serialize(matching.Arguments, JsonDefaults.Options),
                        resultText,
                        result.Exception is not null || resultText.StartsWith(ToolResultMarkers.ErrorPrefix, StringComparison.Ordinal)));
                    break;
            }
        }

        return records;
    }

    private static string ResultText(object? result)
    {
        return result switch
        {
            null => string.Empty,
            string text => text,
            JsonElement element => element.GetRawText(),
            _ => JsonSerializer.Serialize(result, JsonDefaults.Options)
        };
    }
}
