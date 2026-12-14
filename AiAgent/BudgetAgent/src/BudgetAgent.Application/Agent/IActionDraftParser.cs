using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Agent;

public interface IActionDraftParser
{
    ActionDraft? Parse(string toolResult);
}
