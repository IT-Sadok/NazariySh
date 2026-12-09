using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class OrderLedger(
    IExecutedOrderRepository executedOrderRepository,
    IUnitOfWork unitOfWork,
    IOrderExecutionLock executionLock,
    ITimeProvider clock) : IOrderLedger
{
    public async Task<OrderResult> ExecuteAsync(string idempotencyKey, OrderFingerprint request, Func<Task<OrderDraft>> placeOrder, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new ValidationException("Idempotency-Key header is required.");
        }

        await executionLock.WaitAsync(cancellationToken);
        try
        {
            var existing = await executedOrderRepository.FindByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
            if (existing is not null)
            {
                if (!request.Matches(existing))
                {
                    throw new ConflictException($"Idempotency-Key '{idempotencyKey}' was already used for a different request.");
                }

                return new OrderResult(ExecutedOrderResponse.From(existing), Created: false);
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
            return new OrderResult(ExecutedOrderResponse.From(order), Created: true);
        }
        finally
        {
            executionLock.Release();
        }
    }

    public async Task<ExecutedOrderResponse> GetByIdAsync(int orderId, CancellationToken cancellationToken)
    {
        var order = await executedOrderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException($"Order '{orderId}' was not found.");

        return ExecutedOrderResponse.From(order);
    }

    public async Task<IReadOnlyList<ExecutedOrderResponse>> GetAllAsync(int? brandId, CancellationToken cancellationToken)
    {
        var all = await executedOrderRepository.GetAllAsync(brandId, cancellationToken);
        return all.Select(ExecutedOrderResponse.From).ToList();
    }
}
