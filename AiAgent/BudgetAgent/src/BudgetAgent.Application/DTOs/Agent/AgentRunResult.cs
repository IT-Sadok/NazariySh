using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.DTOs.Proposals;

namespace BudgetAgent.Application.DTOs.Agent;

public record AgentRunResult(
    string RunId,
    string Outcome,
    string Answer,
    bool Grounded,
    IReadOnlyList<string> UngroundedFigures,
    ProposalView? Proposal,
    RunUsage Usage,
    IReadOnlyList<ToolCallRecord> ToolCalls,
    long LatencyMs);
