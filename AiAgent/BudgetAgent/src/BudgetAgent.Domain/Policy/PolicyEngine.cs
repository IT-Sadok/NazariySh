using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Options;

namespace BudgetAgent.Domain.Policy;

public static class PolicyEngine
{
    public static PolicyEvaluation Evaluate(
        ProposedAction action,
        BudgetSnapshot snapshot,
        double confidence,
        PolicyOptions options,
        DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(options);

        var typePolicy = options.For(action.Type);
        var limit = options.SpendLimitFor(action.BrandId);

        PolicyEvaluation Result(PolicyDecision decision, int rule, string reason, bool shadow = false)
        {
            return new PolicyEvaluation(decision, rule, reason, options.Version, confidence, typePolicy.AutoThreshold, typePolicy.ApprovalThreshold, limit, shadow);
        }

        if (options.KillSwitch)
        {
            return Result(PolicyDecision.NotifyOnly, 1, "Kill switch is on.");
        }

        var maxDataAge = TimeSpan.FromMinutes(options.MaxDataAgeInMinutes);

        if (now - snapshot.AsOf > maxDataAge || now - snapshot.LastSyncedAt > maxDataAge)
        {
            return Result(PolicyDecision.NotifyOnly, 1, "Source data is stale.");
        }

        if (snapshot.DataQualityFlags.Count > 0)
        {
            return Result(PolicyDecision.NotifyOnly, 1, $"Data-quality flags: {string.Join(", ", snapshot.DataQualityFlags)}.");
        }

        var available = snapshot.AvailableFor(action);
        if (action.Amount > available)
        {
            return Result(PolicyDecision.Reject, 2, $"Amount {action.Amount} exceeds the available balance {available} {snapshot.Currency} for {action.Type}.");
        }

        if (confidence < typePolicy.ApprovalThreshold)
        {
            return Result(PolicyDecision.NotifyOnly, 3, $"Confidence {confidence} is below the approval threshold {typePolicy.ApprovalThreshold}.");
        }

        if (action.Amount > limit)
        {
            return Result(PolicyDecision.AskHuman, 4, $"Amount {action.Amount} exceeds the brand spend limit {limit}.");
        }

        if (!action.Reversible)
        {
            return Result(PolicyDecision.AskHuman, 5, "Action is not reversible.");
        }

        if (!typePolicy.AutoExecuteEnabled)
        {
            return Result(PolicyDecision.AskHuman, 5, $"Automatic execution is not enabled for {action.Type}.");
        }

        if (confidence >= typePolicy.AutoThreshold)
        {
            return options.ShadowMode
                ? Result(PolicyDecision.AskHuman, 6, "Would auto-execute, but shadow mode is on.", shadow: true)
                : Result(PolicyDecision.AutoExecute, 6, $"Confidence {confidence} is at or above {typePolicy.AutoThreshold}.");
        }

        return Result(PolicyDecision.AskHuman, 7, $"Confidence {confidence} is between the approval threshold {typePolicy.ApprovalThreshold} and the auto threshold {typePolicy.AutoThreshold}.");
    }
}
