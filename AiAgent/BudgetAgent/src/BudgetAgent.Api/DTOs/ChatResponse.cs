using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.DTOs.Proposals;

namespace BudgetAgent.Api.DTOs;

public record ChatResponse(
    string RunId,
    string Outcome,
    string Answer,
    bool Grounded,
    IReadOnlyList<string> UngroundedFigures,
    ProposalView? Proposal,
    RunUsage Usage,
    IReadOnlyList<string> ToolCalls,
    long LatencyMs);
