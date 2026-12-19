using BudgetAgent.Application.Models.Proposals;

namespace BudgetAgent.Application.Proposals;

public interface IProposalService
{
    Task<ProposalResponse> SubmitAsync(SubmitProposalRequest request, CancellationToken cancellationToken);

    Task<ProposalResponse> AcceptAsync(int proposalId, CancellationToken cancellationToken);

    Task<ProposalResponse> RejectAsync(int proposalId, string? reason, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProposalResponse>> GetAllAsync(ProposalsQueryRequest request, CancellationToken cancellationToken);

    Task<ProposalDetailsResponse> GetAsync(int id, CancellationToken cancellationToken);

    Task<int> ExpireDueAsync(CancellationToken cancellationToken);
}
