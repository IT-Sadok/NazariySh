namespace CompanyManagement.Application.Models.Invoices;

public record NewInvoiceRequest(int BrandId, int SupplierId, decimal Amount);
