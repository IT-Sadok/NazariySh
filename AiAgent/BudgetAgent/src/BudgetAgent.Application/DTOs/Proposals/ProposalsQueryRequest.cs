using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.DTOs.Proposals;

public record ProposalsQueryRequest(ProposalStatus? Status = null, int? BrandId = null);
