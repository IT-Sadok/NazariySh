using CompanyManagement.Application.Models.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;
using FluentValidation;

namespace CompanyManagement.Application.Services;

public class PurchaseOrderService(
    IPurchaseOrderRepository purchaseOrderRepository,
    IClientRepository clientRepository,
    IPoBalanceService poBalanceService,
    IUnitOfWork unitOfWork,
    ITimeProvider clock,
    IValidator<PoChangeRequest> changeValidator) : IPurchaseOrderService
{
    public async Task<PurchaseOrderResponse> GetByIdAsync(int poId, CancellationToken cancellationToken)
    {
        var po = await purchaseOrderRepository.GetByIdAsync(poId, cancellationToken)
            ?? throw new NotFoundException($"PO '{poId}' was not found.");

        var balance = await poBalanceService.GetAsync(po, cancellationToken);
        return po.ToResponse(balance);
    }

    public async Task<IReadOnlyList<PurchaseOrderResponse>> GetAllAsync(PurchaseOrdersQueryRequest request, CancellationToken cancellationToken)
    {
        if (request.ClientId is { } clientId && !await clientRepository.ExistsAsync(clientId, cancellationToken))
        {
            throw new NotFoundException($"Client '{clientId}' was not found.");
        }

        var pos = await purchaseOrderRepository.GetAllAsync(request, cancellationToken);
        var balances = await poBalanceService.GetAllAsync(pos, cancellationToken);
        return pos.Select(po => po.ToResponse(balances[po.Id])).ToList();
    }

    public async Task AddLineAsync(PoChangeRequest request, CancellationToken cancellationToken)
    {
        await changeValidator.ValidateAndThrowAsync(request, cancellationToken);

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
}
