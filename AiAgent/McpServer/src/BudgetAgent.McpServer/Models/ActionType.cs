using System.Text.Json.Serialization;

namespace BudgetAgent.McpServer.Models;

[JsonConverter(typeof(JsonStringEnumConverter<ActionType>))]
public enum ActionType
{
    NoAction,
    TopUp,
    BuyPlacements,
    SwitchSupplier
}
