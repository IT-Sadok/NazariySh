using System.Text.Json.Serialization;

namespace BudgetAgent.McpServer.Models;

[JsonConverter(typeof(JsonStringEnumConverter<DataQualityFlag>))]
public enum DataQualityFlag
{
    StaleData,
    InvoicedExceedsDelivered,
    MissingDeliveryDays,
    MixedCurrency
}
