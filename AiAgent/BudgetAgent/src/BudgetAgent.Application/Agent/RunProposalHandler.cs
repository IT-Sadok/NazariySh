using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Models.Agent;
using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Grounding;
using BudgetAgent.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BudgetAgent.Application.Agent;

public class RunProposalHandler(
    IProposalService proposalService,
    IActionDraftParser draftParser,
    IAuditLog audit,
    ILogger<RunProposalHandler> logger) : IRunProposalHandler
{
    public async Task<ProposalResponse?> HandleAsync(
        string runId,
        AgentRunRequest request,
        string outcome,
        GroundingResult grounding,
        IReadOnlyList<ToolCallRecord> toolCalls,
        CancellationToken cancellationToken)
    {
        var drafts = toolCalls
            .Where(c => c.Name == AgentToolNames.ProposeAction && !c.IsError)
            .Select(c => draftParser.Parse(c.Result))
            .OfType<ActionDraft>()
            .ToList();

        if (drafts.Count == 0)
        {
            return null;
        }

        if (drafts.Count > 1)
        {
            audit.Write(runId, AuditEventType.ExtraProposalsIgnored, new { kept = drafts[0].DraftId, ignored = drafts.Skip(1).Select(d => d.DraftId) });
        }

        var draft = drafts[0];
        if (outcome != RunOutcome.Answered)
        {
            audit.Write(runId, AuditEventType.ProposalDiscarded, new { draft.DraftId, reason = $"Run ended with {outcome}." });
            return null;
        }

        if (draft.Type == ActionType.NoAction)
        {
            audit.Write(runId, AuditEventType.NoActionProposed, new { draft.DraftId, draft.Rationale });
            return null;
        }

        var evidence = toolCalls
            .Where(c => c.Name != AgentToolNames.ProposeAction && !c.IsError)
            .Select(c => $"{c.Name}#{c.CallId}")
            .Concat(draft.Evidence)
            .Distinct()
            .ToList();

        var forceNotify = grounding.IsGrounded
            ? null
            : $"Answer quoted figures not found in tool results ({string.Join(", ", grounding.UngroundedFigures)}).";

        try
        {
            return await proposalService.SubmitAsync(
                new SubmitProposalRequest(draft, evidence, new RunContext(runId, request.UserId, request.Trigger), forceNotify),
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Proposal {DraftId} from run {RunId} could not be submitted", draft.DraftId, runId);
            audit.Write(runId, AuditEventType.ProposalDiscarded, new { draft.DraftId, reason = ex.Message });
            return null;
        }
    }
}
