namespace BudgetAgent.McpServer.Models;

public record InvoicePageRequest(int BrandId, DateOnly? From, DateOnly? To, int Page, int PageSize);
