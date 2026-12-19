using System.ComponentModel;
using BudgetAgent.McpServer.Enums;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;
using BudgetAgent.McpServer.Tools.Models;
using ModelContextProtocol.Server;

namespace BudgetAgent.McpServer.Tools;

[McpServerToolType]
public class ProposalTools(IUserContext userContext, IProposalService proposalService)
{
    [McpServerTool(Name = "propose_action", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Records ONE recommended budget action as a draft for review. It does not execute anything. Call it at most once per conversation, " +
                 "after reading get_budget_snapshot. actionType is one of: TopUp (increase a campaign budget from the PO's available-to-allocate money; needs campaignId), " +
                 "BuyPlacements (buy more of a placement; needs campaignId and placementId), SwitchSupplier (move budget from one supplier to another; " +
                 "needs campaignId, fromSupplierId, toSupplierId), NoAction. amount is in the PO currency, rounded to whole units. " +
                 "rationale must explain the recommendation using only figures from tool results.")]
    public async Task<ProposeActionResult> ProposeAction(
        [Description("Brand id (a number).")] int brandId,
        [Description("TopUp, BuyPlacements, SwitchSupplier or NoAction.")] string actionType,
        [Description("Amount in the PO currency. Use 0 for NoAction.")] decimal amount,
        [Description("ISO currency code of the PO, for example EUR.")] string currency,
        [Description("Why this action, quoting figures from tool results.")] string rationale,
        [Description("Campaign id (TopUp, BuyPlacements, SwitchSupplier).")] int? campaignId = null,
        [Description("Placement id (BuyPlacements).")] int? placementId = null,
        [Description("Supplier to move budget away from (SwitchSupplier).")] int? fromSupplierId = null,
        [Description("Supplier to move budget to (SwitchSupplier).")] int? toSupplierId = null,
        [Description("Names of the tools whose results support this proposal, for example ['get_budget_snapshot'].")] string[]? evidence = null,
        CancellationToken ct = default)
    {
        await userContext.EnsureBrandAccessAsync(brandId, ct);

        if (!Enum.TryParse<ActionType>(actionType, ignoreCase: true, out var type) || !Enum.IsDefined(type))
        {
            throw ToolErrors.Invalid("actionType must be TopUp, BuyPlacements, SwitchSupplier or NoAction.");
        }

        var request = new ProposeActionRequest(
            brandId,
            type,
            amount,
            currency,
            rationale,
            campaignId,
            placementId,
            fromSupplierId,
            toSupplierId,
            evidence ?? []);

        var proposal = await proposalService.CreateDraftAsync(request, ct);

        return new ProposeActionResult(
            "Proposed",
            proposal,
            "Draft recorded for review. Nothing has been executed; the policy engine decides whether it runs, goes to a person, or only notifies.");
    }
}
