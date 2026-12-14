using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Models.Proposals;

public record ProposalsQueryRequest(ProposalStatus? Status = null, int? BrandId = null);
