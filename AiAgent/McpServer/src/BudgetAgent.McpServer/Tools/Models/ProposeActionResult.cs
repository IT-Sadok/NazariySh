using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Tools.Models;

public record ProposeActionResult(string Status, ActionDraft Proposal, string Note);
