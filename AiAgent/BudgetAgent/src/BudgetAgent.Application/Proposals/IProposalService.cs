using BudgetAgent.Application.Models.Proposals;

namespace BudgetAgent.Application.Proposals;

public interface IProposalService
{
    Task<ProposalView> SubmitAsync(SubmitProposalRequest request, CancellationToken cancellationToken);

    Task<ProposalView> AcceptAsync(int proposalId, CancellationToken cancellationToken);

    Task<ProposalView> RejectAsync(int proposalId, string? reason, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProposalView>> GetAllAsync(ProposalsQueryRequest request, CancellationToken cancellationToken);

    Task<ProposalDetailsResponse> GetAsync(int id, CancellationToken cancellationToken);

    Task<int> ExpireDueAsync(CancellationToken cancellationToken);
}
