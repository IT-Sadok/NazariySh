using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Models.Proposals;

public record SubmitProposalRequest(
    ActionDraft Draft,
    IReadOnlyList<string> EvidenceRefs,
    RunContext Context,
    string? ForceNotifyReason);
