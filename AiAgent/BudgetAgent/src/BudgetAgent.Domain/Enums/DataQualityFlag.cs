using System.Text.Json.Serialization;

namespace BudgetAgent.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<DataQualityFlag>))]
public enum DataQualityFlag
{
    StaleData,
    InvoicedExceedsDelivered,
    MissingDeliveryDays,
    MixedCurrency
}
