using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Enums;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;
using BudgetAgent.McpServer.Tools;

namespace BudgetAgent.McpServer.Services;

public class ProposalService(ICompanyApiClient companyApi, ISnapshotService snapshots) : IProposalService
{
    private const int MaxRationaleLength = 2000;

    public async Task<ActionDraft> CreateDraftAsync(ProposeActionRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Rationale) || request.Rationale.Length > MaxRationaleLength)
        {
            throw ToolErrors.Invalid($"rationale is required and must be at most {MaxRationaleLength} characters.");
        }

        var po = await snapshots.GetActivePoAsync(request.BrandId, ct);
        if (!string.Equals(request.Currency, po.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw ToolErrors.Invalid($"currency must be the PO currency {po.Currency}.");
        }

        var amount = Math.Round(request.Amount, 2);
        if (request.Type == ActionType.NoAction)
        {
            amount = 0;
        }
        else
        {
            if (amount <= 0)
            {
                throw ToolErrors.Invalid("amount must be positive for this action type.");
            }

            await ValidateTargetsAsync(request, ct);
        }

        return new ActionDraft
        {
            DraftId = $"draft-{Guid.NewGuid():N}"[..18],
            Type = request.Type,
            BrandId = request.BrandId,
            PoId = po.Id,
            CampaignId = request.CampaignId,
            PlacementId = request.PlacementId,
            FromSupplierId = request.FromSupplierId,
            ToSupplierId = request.ToSupplierId,
            Amount = amount,
            Currency = po.Currency,
            Rationale = request.Rationale.Trim(),
            Evidence = request.Evidence
        };
    }

    private async Task ValidateTargetsAsync(ProposeActionRequest request, CancellationToken ct)
    {
        var campaign = request.CampaignId is null ? null : await companyApi.GetCampaignAsync(request.CampaignId.Value, ct);
        if (campaign is null || campaign.BrandId != request.BrandId)
        {
            throw ToolErrors.Invalid("campaignId is required and must be a campaign of this brand (see get_budget_snapshot).");
        }

        if (request.Type == ActionType.BuyPlacements)
        {
            var placement = request.PlacementId is null ? null : await companyApi.GetPlacementAsync(request.PlacementId.Value, ct);
            if (placement is null)
            {
                throw ToolErrors.Invalid("placementId is required for BuyPlacements and must exist (see get_placement_performance).");
            }
        }

        if (request.Type == ActionType.SwitchSupplier)
        {
            var fromSupplierId = request.FromSupplierId;
            var toSupplierId = request.ToSupplierId;
            if (fromSupplierId is null || toSupplierId is null || fromSupplierId == toSupplierId
                || await companyApi.GetSupplierAsync(fromSupplierId.Value, ct) is null
                || await companyApi.GetSupplierAsync(toSupplierId.Value, ct) is null)
            {
                throw ToolErrors.Invalid("SwitchSupplier needs two different, existing supplier ids in fromSupplierId and toSupplierId.");
            }

            if (!await companyApi.HasDeliveriesAsync(campaign.Id, fromSupplierId.Value, ct))
            {
                throw ToolErrors.Invalid($"fromSupplierId {fromSupplierId} has no deliveries on campaign {campaign.Id}, so there is no budget to move away from it.");
            }
        }
    }
}
