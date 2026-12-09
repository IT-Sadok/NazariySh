namespace BudgetAgent.McpServer.CompanyApi.Models;

public record InvoicePageDto(IReadOnlyList<InvoiceDto> Items, int PageNumber, int PageSize, int TotalCount, decimal TotalAmount);
