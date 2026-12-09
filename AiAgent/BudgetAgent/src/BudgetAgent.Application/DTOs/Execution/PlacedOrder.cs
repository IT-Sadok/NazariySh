namespace BudgetAgent.Application.DTOs.Execution;

public record PlacedOrder(
    int Id,
    string Kind,
    int BrandId,
    decimal Amount,
    string Currency,
    string IdempotencyKey,
    bool Replayed);
