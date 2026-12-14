using System.Data;
using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class OrderService(
    IExecutedOrderRepository executedOrderRepository,
    IUnitOfWork unitOfWork,
    ITimeProvider clock) : IOrderService
{
    public async Task<OrderResult> ExecuteAsync(string idempotencyKey, OrderFingerprint request, Func<Task<OrderDraft>> placeOrder, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new ValidationException("Idempotency-Key header is required.");
        }

        // Read committed on purpose: each read after the lock must see orders committed by the previous holder,
        // while a repeatable-read snapshot would be taken before the lock is granted.
        await using var transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
        await executedOrderRepository.LockForExecutionAsync(cancellationToken);

        var existing = await executedOrderRepository.FindByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (existing is not null)
        {
            if (!request.Matches(existing))
            {
                throw new ConflictException($"Idempotency-Key '{idempotencyKey}' was already used for a different request.");
            }

            return new OrderResult(existing.ToResponse(), Created: false);
        }

        // Entities the callback changes are saved with the order below, by the same unit of work.
        var draft = await placeOrder();

        var order = new ExecutedOrder
        {
            Kind = draft.Kind,
            BrandId = draft.BrandId,
            CampaignId = draft.CampaignId,
            PlacementId = draft.PlacementId,
            FromSupplierId = draft.FromSupplierId,
            ToSupplierId = draft.ToSupplierId,
            Amount = draft.Amount,
            Currency = draft.Currency,
            IdempotencyKey = idempotencyKey,
            CreatedAt = clock.UtcNow
        };
        executedOrderRepository.Add(order);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new OrderResult(order.ToResponse(), Created: true);
    }

    public async Task<ExecutedOrderResponse> GetByIdAsync(int orderId, CancellationToken cancellationToken)
    {
        var order = await executedOrderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{orderId}' was not found.");

        return order.ToResponse();
    }

    public async Task<IReadOnlyList<ExecutedOrderResponse>> GetAllAsync(OrdersQueryRequest request, CancellationToken cancellationToken)
    {
        var all = await executedOrderRepository.GetAllAsync(request, cancellationToken);
        return all.Select(x => x.ToResponse()).ToList();
    }
}
