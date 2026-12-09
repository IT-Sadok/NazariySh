using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.DTOs.Proposals;

public record SubmitProposalRequest(
    ActionDraft Draft,
    IReadOnlyList<string> EvidenceRefs,
    RunContext Context,
    string? ForceNotifyReason);
