using BudgetAgent.McpServer.CompanyApi.Models;

namespace BudgetAgent.McpServer.Models;

public record InvoicePageResult(
    int BrandId,
    string Currency,
    DateOnly From,
    DateOnly To,
    decimal TotalInvoiced,
    int TotalItems,
    int Page,
    int PageSize,
    int TotalPages,
    IReadOnlyList<InvoiceModel> Items,
    DateTimeOffset AsOf);
