using CompanyManagement.Application.Common;
using CompanyManagement.Application.DTOs.Invoices;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Domain.Exceptions;

namespace CompanyManagement.Application.Services;

public class InvoiceService(
    IInvoiceRepository invoices,
    IPurchaseOrderRepository purchaseOrders,
    ISupplierRepository suppliers,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IInvoiceService
{
    public async Task<IReadOnlyList<InvoiceResponse>> GetByBrandAsync(int brandId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var byBrand = await invoices.GetByBrandAsync(brandId, from, to, cancellationToken);
        return byBrand.Select(InvoiceResponse.From).ToList();
    }

    public async Task<InvoiceResponse> AddAsync(NewInvoiceRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            throw new ValidationException("Amount must be positive.");
        }

        var today = timeProvider.GetToday();
        var po = await purchaseOrders.FindActiveForUpdateAsync(request.BrandId, today, cancellationToken)
            ?? throw new NotFoundException($"Brand '{request.BrandId}' has no active PO.");

        if (!await suppliers.ExistsAsync(request.SupplierId, cancellationToken))
        {
            throw new NotFoundException($"Supplier '{request.SupplierId}' was not found.");
        }

        var invoice = new Invoice
        {
            BrandId = request.BrandId,
            PoId = po.Id,
            SupplierId = request.SupplierId,
            Date = today,
            Amount = request.Amount,
            Currency = po.Currency
        };
        invoices.Add(invoice);
        po.LastSyncedAt = timeProvider.GetUtcNow();

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return InvoiceResponse.From(invoice);
    }
}
