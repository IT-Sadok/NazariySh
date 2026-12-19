using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IProposalService
{
    Task<ActionDraft> CreateDraftAsync(ProposeActionRequest request, CancellationToken ct);
}
