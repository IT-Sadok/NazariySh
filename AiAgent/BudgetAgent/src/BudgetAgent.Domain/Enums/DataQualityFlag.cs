namespace BudgetAgent.Domain.Enums;

public enum DataQualityFlag
{
    StaleData,
    InvoicedExceedsDelivered,
    MissingDeliveryDays,
    MixedCurrency
}
