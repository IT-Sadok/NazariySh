using BudgetAgent.Application.Models.Proposals;

namespace BudgetAgent.Application.Proposals;

public interface IProposalService
{
    Task<ProposalView> SubmitAsync(SubmitProposalRequest request, CancellationToken cancellationToken);

    Task<ProposalView> AcceptAsync(string proposalId, CancellationToken cancellationToken);

    Task<ProposalView> RejectAsync(string proposalId, string? reason, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProposalView>> GetAllAsync(ProposalsQueryRequest request, CancellationToken cancellationToken);

    Task<ProposalDetailsResponse> GetAsync(string id, CancellationToken cancellationToken);

    int ExpireDue();
}
