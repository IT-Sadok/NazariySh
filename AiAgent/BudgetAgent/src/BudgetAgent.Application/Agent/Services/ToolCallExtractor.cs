using System.Text.Json;
using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Models;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent.Services;

internal sealed class ToolCallExtractor : IToolCallExtractor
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
            if (content is FunctionCallContent call)
            {
                calls[call.CallId] = call;
            }
            else if (content is FunctionResultContent result)
            {
                calls.TryGetValue(result.CallId, out var matchingCall);
                records.Add(ToRecord(result, matchingCall));
            }
        }

        return records;
    }

    private static ToolCallRecord ToRecord(FunctionResultContent result, FunctionCallContent? call)
    {
        var resultText = ResultText(result.Result);
        var arguments = call?.Arguments is null ? NoArguments : JsonSerializer.Serialize(call.Arguments, JsonSerializerOptions.Web);
        var isError = result.Exception is not null || resultText.StartsWith(ToolResultMarkers.ErrorPrefix, StringComparison.Ordinal);

        return new ToolCallRecord(result.CallId, call?.Name ?? UnknownToolName, arguments, resultText, isError);
    }

    private static string ResultText(object? result)
    {
        return result switch
        {
            null => string.Empty,
            string text => text,
            JsonElement element => element.GetRawText(),
            _ => JsonSerializer.Serialize(result, JsonSerializerOptions.Web)
        };
    }
}
