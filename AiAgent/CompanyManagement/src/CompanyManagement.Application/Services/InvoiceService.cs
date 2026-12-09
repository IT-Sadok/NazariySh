using CompanyManagement.Application.DTOs.Invoices;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class InvoiceService(
    IInvoiceRepository invoiceRepository,
    IPurchaseOrderRepository purchaseOrderRepository,
    ISupplierRepository supplierRepository,
    IUnitOfWork unitOfWork,
    ITimeProvider clock) : IInvoiceService
{
    private const int MaxPageSize = 100;

    public async Task<InvoicePageResponse> GetAllPagedAsync(InvoicesQueryRequest request, CancellationToken cancellationToken)
    {
        request.PageSize = Math.Min(request.PageSize, MaxPageSize);

        return await invoiceRepository.GetAllPagedAsync(request, cancellationToken);
    }

    public async Task<InvoiceResponse> AddAsync(NewInvoiceRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            throw new ValidationException("Amount must be positive.");
        }

        var today = clock.Today;
        var po = await purchaseOrderRepository.FindActiveForUpdateAsync(request.BrandId, today, cancellationToken)
            ?? throw new NotFoundException($"Brand '{request.BrandId}' has no active PO.");

        if (!await supplierRepository.ExistsAsync(request.SupplierId, cancellationToken))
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
        invoiceRepository.Add(invoice);
        po.LastSyncedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return InvoiceResponse.From(invoice);
    }
}
