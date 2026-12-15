using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Models.Proposals;

namespace BudgetAgent.Api.Models;

public record ChatResponse(
    string RunId,
    string Outcome,
    string Answer,
    bool Grounded,
    IReadOnlyList<string> UngroundedFigures,
    ProposalResponse? Proposal,
    RunUsage Usage,
    IReadOnlyList<string> ToolCalls,
    long LatencyMs);
