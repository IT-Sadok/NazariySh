namespace CompanyManagement.Application.DTOs.Invoices;

public record NewInvoiceRequest(int BrandId, int SupplierId, decimal Amount);
