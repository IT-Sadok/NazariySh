using CompanyManagement.Application.Models.Invoices;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;
using FluentValidation;

namespace CompanyManagement.Application.Services;

public class InvoiceService(
    IInvoiceRepository invoiceRepository,
    IPurchaseOrderRepository purchaseOrderRepository,
    ISupplierRepository supplierRepository,
    IUnitOfWork unitOfWork,
    ITimeProvider clock,
    IValidator<NewInvoiceRequest> newInvoiceValidator) : IInvoiceService
{
    public async Task<InvoicePageResponse> GetAllPagedAsync(InvoicesQueryRequest request, CancellationToken cancellationToken)
    {
        return await invoiceRepository.GetAllPagedAsync(request, cancellationToken);
    }

    public async Task<InvoiceResponse> AddAsync(NewInvoiceRequest request, CancellationToken cancellationToken)
    {
        await newInvoiceValidator.ValidateAndThrowAsync(request, cancellationToken);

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
        return invoice.ToResponse();
    }
}
