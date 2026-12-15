using BudgetAgent.McpServer.CompanyApi.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface ICampaignService
{
    Task<CampaignModel> GetByIdAsync(int campaignId, CancellationToken ct);
}
