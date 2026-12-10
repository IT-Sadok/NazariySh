using System.Text.Json.Serialization;

namespace BudgetAgent.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<PolicyDecision>))]
public enum PolicyDecision
{
    AutoExecute,
    AskHuman,
    NotifyOnly,
    Reject
}
