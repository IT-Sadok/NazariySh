using System.Text.Json;

namespace BudgetAgent.Infrastructure.Mcp.ToolResultNormalizer;

internal sealed class ToolResultNormalizer : IToolResultNormalizer
{
    private const string TextType = "text";

    public NormalizedToolResult Normalize(object? result)
    {
        var raw = ToRawText(result);

        if (!TryParseObject(raw, out var root))
        {
            return new NormalizedToolResult(raw, IsError: false);
        }

        var isError = root.TryGetProperty("isError", out var errorFlag) && errorFlag.ValueKind == JsonValueKind.True;

        return new NormalizedToolResult(ExtractText(root) ?? raw, isError);
    }

    private static string ToRawText(object? result)
    {
        return result switch
        {
            null => string.Empty,
            string text => text,
            JsonElement element => element.GetRawText(),
            _ => JsonSerializer.Serialize(result, JsonSerializerOptions.Web)
        };
    }

    private static string? ExtractText(JsonElement root)
    {
        // A full CallToolResult: {"content":[{"type":"text","text":"..."}], "isError": ...}
        if (root.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array)
        {
            var texts = content.EnumerateArray()
                .Where(block => block.TryGetProperty("text", out _))
                .Select(block => block.GetProperty("text").GetString() ?? string.Empty)
                .ToList();

            return texts.Count > 0 ? string.Join('\n', texts) : null;
        }

        // A single content block, which McpClientTool returns as-is: {"$type":"text","text":"..."}
        var isTextBlock = HasType(root, "$type") || HasType(root, "type");
        if (isTextBlock && root.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
        {
            return text.GetString();
        }

        return null;
    }

    private static bool HasType(JsonElement root, string property)
    {
        return root.TryGetProperty(property, out var type)
            && type.ValueKind == JsonValueKind.String
            && type.GetString() == TextType;
    }

    private static bool TryParseObject(string text, out JsonElement root)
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
            return root.ValueKind == JsonValueKind.Object;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
