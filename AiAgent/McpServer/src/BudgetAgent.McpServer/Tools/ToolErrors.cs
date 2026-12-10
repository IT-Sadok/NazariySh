using System.Text.Json;
using ModelContextProtocol;

namespace BudgetAgent.McpServer.Tools;

public static class ToolErrors
{
    public static McpException Forbidden(string message) => Create("FORBIDDEN", message, retryable: false);

    public static McpException NotFound(string message) => Create("NOT_FOUND", message, retryable: false);

    public static McpException Invalid(string message) => Create("INVALID_ARGUMENT", message, retryable: false);

    public static McpException Unauthenticated() => Create("UNAUTHENTICATED", "No authenticated caller (bearer token) was supplied.", retryable: false);

    public static McpException Upstream(string message) => Create("UPSTREAM_UNAVAILABLE", message, retryable: true);

    private static McpException Create(string code, string message, bool retryable) =>
        new(JsonSerializer.Serialize(new { error = new { code, message, retryable } }));
}
