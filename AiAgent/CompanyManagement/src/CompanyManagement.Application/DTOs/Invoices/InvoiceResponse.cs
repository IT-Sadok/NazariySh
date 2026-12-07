using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Invoices;

public record InvoiceResponse(
    int Id,
    int BrandId,
    int PoId,
    int SupplierId,
    DateOnly Date,
    decimal Amount, 
    string Currency)
{
    public static InvoiceResponse From(Invoice invoice)
    {
        return new InvoiceResponse(
            invoice.Id,
            invoice.BrandId, 
            invoice.PoId, 
            invoice.SupplierId, 
            invoice.Date, 
            invoice.Amount, 
            invoice.Currency);
    }
}
