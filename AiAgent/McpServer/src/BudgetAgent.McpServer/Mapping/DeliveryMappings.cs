using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Metrics.Models;

namespace BudgetAgent.McpServer.Mapping;

public static class DeliveryMappings
{
    public static DeliveryFact ToFact(this DeliveryModel delivery)
    {
        return new DeliveryFact(
            delivery.Date,
            delivery.CampaignId,
            delivery.SupplierId,
            delivery.PlacementId,
            delivery.Impressions,
            delivery.Clicks,
            delivery.Cost);
    }
}
