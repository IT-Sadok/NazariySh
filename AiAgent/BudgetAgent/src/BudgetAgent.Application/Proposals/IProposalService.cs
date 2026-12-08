using BudgetAgent.Application.DTOs.Proposals;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Proposals;

public interface IProposalService
{
    Task<ProposalView> SubmitAsync(
        ActionDraft draft,
        IReadOnlyList<string> evidenceRefs,
        RunContext context,
        string? forceNotifyReason,
        CancellationToken cancellationToken);

    Task<ProposalView> AcceptAsync(string proposalId, string userId, CancellationToken cancellationToken);

    Task<ProposalView> RejectAsync(string proposalId, string userId, string? reason, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProposalView>> ListAsync(string userId, ProposalStatus? status, int? brandId, CancellationToken cancellationToken);

    Task<ProposalDetailsResponse> GetAsync(string id, string userId, CancellationToken cancellationToken);

    int ExpireDue();
}
