using System.ComponentModel;
using CompanyManagement.Common.Time;
using ModelContextProtocol.Server;

namespace BudgetAgent.McpServer.Tools;

[McpServerToolType]
public class PingTools(ITimeProvider clock)
{
    [McpServerTool(Name = "ping", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Checks that the MCP server is reachable. Returns 'pong' and the server time in UTC.")]
    public string Ping()
    {
        return $"pong {clock.UtcNow:O}";
    }
}
