using System.Text.Json.Serialization;

namespace BudgetAgent.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ActionType>))]
public enum ActionType
{
    NoAction,
    TopUp,
    BuyPlacements,
    SwitchSupplier
}
