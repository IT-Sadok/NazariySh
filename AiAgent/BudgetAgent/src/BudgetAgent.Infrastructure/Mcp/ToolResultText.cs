using System.Text.Json;
using BudgetAgent.Application.Common;

namespace BudgetAgent.Infrastructure.Mcp;

internal static class ToolResultText
{
    public static string Normalize(object? result, out bool isError)
    {
        isError = false;
        var raw = result switch
        {
            null => string.Empty,
            string s => s,
            JsonElement element => element.GetRawText(),
            _ => JsonSerializer.Serialize(result, JsonDefaults.Options)
        };

        if (!TryParse(raw, out var root) || root.ValueKind != JsonValueKind.Object)
        {
            return raw;
        }

        if (root.TryGetProperty("isError", out var errorFlag) && errorFlag.ValueKind == JsonValueKind.True)
        {
            isError = true;
        }

        // Full CallToolResult: {"content":[{"type":"text","text":"..."}], "isError": ...}
        if (root.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array)
        {
            var texts = content.EnumerateArray()
                .Where(c => c.TryGetProperty("text", out _))
                .Select(c => c.GetProperty("text").GetString() ?? string.Empty)
                .ToList();
            if (texts.Count > 0)
            {
                return string.Join("\n", texts);
            }
        }

        // A single content block, which McpClientTool returns as-is: {"$type":"text","text":"..."}
        if (root.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String
            && (IsTextType(root, "$type") || IsTextType(root, "type")))
        {
            return text.GetString() ?? string.Empty;
        }

        return raw;
    }

    private static bool IsTextType(JsonElement root, string property)
    {
        return root.TryGetProperty(property, out var type) && type.ValueKind == JsonValueKind.String && type.GetString() == "text";
    }

    private static bool TryParse(string text, out JsonElement root)
    {
        root = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(text);
            root = document.RootElement.Clone();
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
