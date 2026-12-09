namespace BudgetAgent.McpServer.CompanyApi.Models;

public record InvoiceModel(
    int Id,
    int BrandId,
    int PoId,
    int SupplierId,
    DateOnly Date,
    decimal Amount,
    string Currency);
