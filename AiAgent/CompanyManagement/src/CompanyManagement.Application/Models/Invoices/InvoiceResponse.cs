namespace CompanyManagement.Application.Models.Invoices;

public record InvoiceResponse(
    int Id,
    int BrandId,
    int PoId,
    int SupplierId,
    DateOnly Date,
    decimal Amount,
    string Currency);
