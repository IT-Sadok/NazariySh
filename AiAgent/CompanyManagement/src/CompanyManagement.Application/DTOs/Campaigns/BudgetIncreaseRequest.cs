namespace CompanyManagement.Application.DTOs.Campaigns;

public record BudgetIncreaseRequest(int CampaignId, decimal Amount, string Currency) : IMoneyRequest;
