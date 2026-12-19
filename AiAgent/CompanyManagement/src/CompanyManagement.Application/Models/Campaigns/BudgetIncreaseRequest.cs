namespace CompanyManagement.Application.Models.Campaigns;

public record BudgetIncreaseRequest(int CampaignId, decimal Amount, string Currency) : IMoneyRequest;
