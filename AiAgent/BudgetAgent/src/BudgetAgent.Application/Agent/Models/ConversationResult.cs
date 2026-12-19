using BudgetAgent.Domain.Grounding;

namespace BudgetAgent.Application.Agent.Models;

public record ConversationResult(string Answer, string Outcome, GroundingResult Grounding);
