using System.Text.Json;
using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Common;
using BudgetAgent.Domain.Grounding;

namespace BudgetAgent.Application.Agent;

public class AnswerGroundingService(INumberGroundingValidator validator, IActionDraftParser draftParser) : IAnswerGroundingService
{
    public GroundingResult Check(string answer, IEnumerable<ToolCallRecord> toolCalls, string userMessage)
    {
        var sources = toolCalls
            .Where(c => !c.IsError)
            .Select(GroundingSource)
            .Append(userMessage);

        return validator.Validate(answer, sources);
    }

    // The propose_action result echoes the model's own rationale and evidence, so only the fields the tool validated may ground figures.
    private string GroundingSource(ToolCallRecord call)
    {
        if (call.Name != AgentToolNames.ProposeAction)
        {
            return call.Result;
        }

        var draft = draftParser.Parse(call.Result);
        if (draft is null)
        {
            return string.Empty;
        }

        return JsonSerializer.Serialize(
            new { draft.Amount, draft.Currency, draft.BrandId, draft.PoId, draft.CampaignId, draft.PlacementId, draft.FromSupplierId, draft.ToSupplierId },
            JsonDefaults.Options);
    }
}
