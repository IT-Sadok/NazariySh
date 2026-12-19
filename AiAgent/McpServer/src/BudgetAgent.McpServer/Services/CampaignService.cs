using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Tools;

namespace BudgetAgent.McpServer.Services;

public class CampaignService(ICompanyApiClient companyApi) : ICampaignService
{
    public async Task<CampaignModel> GetByIdAsync(int campaignId, CancellationToken ct)
    {
        return await companyApi.GetCampaignAsync(campaignId, ct)
            ?? throw ToolErrors.NotFound($"Campaign '{campaignId}' was not found.");
    }
}
