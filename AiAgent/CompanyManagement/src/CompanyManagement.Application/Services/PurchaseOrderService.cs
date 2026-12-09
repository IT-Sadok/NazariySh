using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class PurchaseOrderService(
    IPurchaseOrderRepository purchaseOrderRepository,
    IPoBalanceService poBalanceService,
    IUnitOfWork unitOfWork,
    ITimeProvider clock) : IPurchaseOrderService
{
    public async Task<PurchaseOrderResponse> GetByIdAsync(int poId, CancellationToken cancellationToken)
    {
        var po = await purchaseOrderRepository.FindAsync(poId, cancellationToken)
            ?? throw new NotFoundException($"PO '{poId}' was not found.");

        return await ToResponseAsync(po, cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseOrderResponse>> GetByBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        var byBrand = await purchaseOrderRepository.GetByBrandAsync(brandId, cancellationToken);
        return await ToResponsesAsync(byBrand, cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseOrderResponse>> GetByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        var byClient = await purchaseOrderRepository.GetByClientAsync(clientId, cancellationToken);
        return await ToResponsesAsync(byClient, cancellationToken);
    }

    public async Task AddLineAsync(PoChangeRequest request, CancellationToken cancellationToken)
    {
        if (request.AddAmount <= 0)
        {
            throw new ValidationException("AddAmount must be positive.");
        }

        var po = await purchaseOrderRepository.FindForUpdateAsync(request.PoId, cancellationToken)
            ?? throw new NotFoundException($"PO '{request.PoId}' was not found.");

        po.Lines.Add(new PoLine
        {
            PoId = po.Id,
            Description = request.Description ?? "Amendment",
            Amount = request.AddAmount,
            Currency = po.Currency
        });
        po.LastSyncedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<PurchaseOrderResponse>> ToResponsesAsync(
        IReadOnlyList<PurchaseOrder> pos,
        CancellationToken cancellationToken)
    {
        var responses = new List<PurchaseOrderResponse>(pos.Count);
        foreach (var po in pos)
        {
            responses.Add(await ToResponseAsync(po, cancellationToken));
        }

        return responses;
    }

    private async Task<PurchaseOrderResponse> ToResponseAsync(PurchaseOrder po, CancellationToken cancellationToken)
    {
        var balance = await poBalanceService.GetAsync(po, cancellationToken);
        return PurchaseOrderResponse.From(po, balance);
    }
}
