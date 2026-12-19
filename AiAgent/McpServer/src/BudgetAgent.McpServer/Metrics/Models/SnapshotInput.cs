namespace BudgetAgent.McpServer.Metrics.Models;

public record SnapshotInput
{
    public required int BrandId { get; init; }

    public required string BrandName { get; init; }

    public required int PoId { get; init; }

    public required string Currency { get; init; }

    public required DateOnly PoStart { get; init; }

    public required DateOnly PoEnd { get; init; }

    public required decimal PoTotal { get; init; }

    public required bool MixedCurrency { get; init; }

    public required IReadOnlyList<CampaignInput> Campaigns { get; init; }

    public required IReadOnlyList<SupplierInput> Suppliers { get; init; }

    public required IReadOnlyList<DeliveryFact> Deliveries { get; init; }

    public required decimal Invoiced { get; init; }

    public required DateTimeOffset LastSyncedAt { get; init; }
}
