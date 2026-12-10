namespace BudgetAgent.McpServer.CompanyApi.Models;

public record InvoicesQuery(DateOnly From, DateOnly To, int? PoId = null, int Page = 1, int PageSize = 50);
