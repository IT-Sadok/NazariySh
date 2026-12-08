namespace BudgetAgent.Application.Execution;

public record PlacedOrder(int Id, string Kind, int BrandId, decimal Amount, string Currency, string IdempotencyKey)
{
    public bool Replayed { get; init; }
}
