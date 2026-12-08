namespace BudgetAgent.McpServer.Models;

public record SupplierSpend(
    int SupplierId,
    string SupplierName,
    decimal Cost,
    long Impressions,
    long Clicks,
    decimal CtrPercent,
    decimal Ecpm,
    decimal ShareOfSpendPercent);
