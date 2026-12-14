using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Mapping;

public static class ProposalSnapshotMappings
{
    public static ProposalSnapshot ToEntity(this BudgetSnapshot snapshot)
    {
        return new ProposalSnapshot
        {
            BrandId = snapshot.BrandId,
            BrandName = snapshot.BrandName,
            PoId = snapshot.PoId,
            Currency = snapshot.Currency,
            PoStart = snapshot.PoStart,
            PoEnd = snapshot.PoEnd,
            PoTotal = snapshot.PoTotal,
            Allocated = snapshot.Allocated,
            AvailableToAllocate = snapshot.AvailableToAllocate,
            Delivered = snapshot.Delivered,
            Invoiced = snapshot.Invoiced,
            AllocatedRemaining = snapshot.AllocatedRemaining,
            PoRemaining = snapshot.PoRemaining,
            BurnRatePerDay = snapshot.BurnRatePerDay,
            BurnWindowDays = snapshot.BurnWindowDays,
            PacingRatio = snapshot.PacingRatio,
            ExpectedToDate = snapshot.ExpectedToDate,
            DaysElapsed = snapshot.DaysElapsed,
            DaysRemaining = snapshot.DaysRemaining,
            ProjectedDepletionDate = snapshot.ProjectedDepletionDate,
            ProjectedEndSpend = snapshot.ProjectedEndSpend,
            ForecastCv = snapshot.ForecastCv,
            AsOf = snapshot.AsOf,
            LastSyncedAt = snapshot.LastSyncedAt,
            DataQualityFlags = [.. snapshot.DataQualityFlags],
            Suppliers = snapshot.Suppliers.Select(s => new ProposalSnapshotSupplier
            {
                SupplierId = s.SupplierId,
                SupplierName = s.SupplierName,
                Cost = s.Cost,
                Impressions = s.Impressions,
                Clicks = s.Clicks,
                CtrPercent = s.CtrPercent,
                Ecpm = s.Ecpm,
                ShareOfSpendPercent = s.ShareOfSpendPercent
            }).ToList(),
            Campaigns = snapshot.Campaigns.Select(c => new ProposalSnapshotCampaign
            {
                CampaignId = c.CampaignId,
                Name = c.Name,
                Budget = c.Budget,
                Delivered = c.Delivered,
                Committed = c.Committed,
                Remaining = c.Remaining
            }).ToList()
        };
    }

    public static BudgetSnapshot ToModel(this ProposalSnapshot snapshot)
    {
        return new BudgetSnapshot
        {
            BrandId = snapshot.BrandId,
            BrandName = snapshot.BrandName,
            PoId = snapshot.PoId,
            Currency = snapshot.Currency,
            PoStart = snapshot.PoStart,
            PoEnd = snapshot.PoEnd,
            PoTotal = snapshot.PoTotal,
            Allocated = snapshot.Allocated,
            AvailableToAllocate = snapshot.AvailableToAllocate,
            Delivered = snapshot.Delivered,
            Invoiced = snapshot.Invoiced,
            AllocatedRemaining = snapshot.AllocatedRemaining,
            PoRemaining = snapshot.PoRemaining,
            BurnRatePerDay = snapshot.BurnRatePerDay,
            BurnWindowDays = snapshot.BurnWindowDays,
            PacingRatio = snapshot.PacingRatio,
            ExpectedToDate = snapshot.ExpectedToDate,
            DaysElapsed = snapshot.DaysElapsed,
            DaysRemaining = snapshot.DaysRemaining,
            ProjectedDepletionDate = snapshot.ProjectedDepletionDate,
            ProjectedEndSpend = snapshot.ProjectedEndSpend,
            ForecastCv = snapshot.ForecastCv,
            AsOf = snapshot.AsOf,
            LastSyncedAt = snapshot.LastSyncedAt,
            DataQualityFlags = [.. snapshot.DataQualityFlags],
            Suppliers = snapshot.Suppliers
                .Select(s => new SupplierSpend(s.SupplierId, s.SupplierName, s.Cost, s.Impressions, s.Clicks, s.CtrPercent, s.Ecpm, s.ShareOfSpendPercent))
                .ToList(),
            Campaigns = snapshot.Campaigns
                .Select(c => new CampaignBudget(c.CampaignId, c.Name, c.Budget, c.Delivered, c.Committed, c.Remaining))
                .ToList()
        };
    }
}
