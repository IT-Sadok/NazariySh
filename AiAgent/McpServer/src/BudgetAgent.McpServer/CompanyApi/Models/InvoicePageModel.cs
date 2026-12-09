namespace BudgetAgent.McpServer.CompanyApi.Models;

public record InvoicePageModel(IReadOnlyList<InvoiceModel> Items, int PageNumber, int PageSize, int TotalCount, decimal TotalAmount);
