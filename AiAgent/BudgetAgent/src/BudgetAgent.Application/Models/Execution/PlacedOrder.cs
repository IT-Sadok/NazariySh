namespace BudgetAgent.Application.Models.Execution;

public record PlacedOrder(
    int Id,
    string Kind,
    int BrandId,
    decimal Amount,
    string Currency,
    string IdempotencyKey,
    bool Replayed);
