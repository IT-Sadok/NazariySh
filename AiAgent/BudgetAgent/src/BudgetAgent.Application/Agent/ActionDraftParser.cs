using System.Text.Json;
using BudgetAgent.Application.Common;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Agent;

public class ActionDraftParser : IActionDraftParser
{
    private const string ProposalProperty = "proposal";

    public ActionDraft? Parse(string toolResult)
    {
        if (string.IsNullOrWhiteSpace(toolResult))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(toolResult);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var proposal = root.TryGetProperty(ProposalProperty, out var nested) ? nested : root;
            return proposal.Deserialize<ActionDraft>(JsonDefaults.Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
