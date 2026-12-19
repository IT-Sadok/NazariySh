using CompanyManagement.Application.Models.Invoices;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class InvoiceMappings
{
    public static InvoiceResponse ToResponse(this Invoice invoice)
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
