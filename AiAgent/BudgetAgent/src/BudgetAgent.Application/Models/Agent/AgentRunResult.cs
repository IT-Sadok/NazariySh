using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Models.Proposals;

namespace BudgetAgent.Application.Models.Agent;

public record AgentRunResult(
    string RunId,
    string Outcome,
    string Answer,
    bool Grounded,
    IReadOnlyList<string> UngroundedFigures,
    ProposalResponse? Proposal,
    RunUsage Usage,
    IReadOnlyList<ToolCallRecord> ToolCalls,
    long LatencyMs);
