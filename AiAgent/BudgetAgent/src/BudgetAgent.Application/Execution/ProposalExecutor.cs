using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Mapping;
using BudgetAgent.Application.Models.Execution;
using BudgetAgent.Application.Models.Notifications;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Notifications;
using BudgetAgent.Application.Policy;
using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Proposals;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.Logging;

namespace BudgetAgent.Application.Execution;

public class ProposalExecutor(
    IProposalStore store,
    ICompanyOrderGateway orderGateway,
    IBudgetDataReader dataReader,
    IPolicyState policyState,
    INotificationStore notifications,
    IAuditLog audit,
    ITimeProvider clock,
    ILogger<ProposalExecutor> logger) : IProposalExecutor
{
    private static readonly TimeSpan ExecutionTimeout = TimeSpan.FromSeconds(60);

    private readonly SemaphoreSlim _gate = new(1, 1);

    // Deliberately not tied to the caller's request: once an order may be placed, its outcome must be recorded even if the client disconnects.
    public async Task ExecuteAsync(Proposal proposal, string actor)
    {
        if (proposal.Status == ProposalStatus.Executed)
        {
            return;
        }

        if (proposal.Status is not (ProposalStatus.Accepted or ProposalStatus.AutoApproved))
        {
            throw new ConflictException($"Proposal '{proposal.Id}' is {proposal.Status} and cannot be executed.");
        }

        using var timeout = new CancellationTokenSource(ExecutionTimeout);
        var entered = false;
        try
        {
            await _gate.WaitAsync(timeout.Token);
            entered = true;
            await ExecuteExclusiveAsync(proposal, actor, timeout.Token);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Execution of proposal {ProposalId} failed", proposal.Id);
            if (proposal.Status is ProposalStatus.Accepted or ProposalStatus.AutoApproved)
            {
                Fail(proposal, actor, FailureReason(ex));
            }
        }
        finally
        {
            if (entered)
            {
                _gate.Release();
            }
        }
    }

    private async Task ExecuteExclusiveAsync(Proposal proposal, string actor, CancellationToken cancellationToken)
    {
        var failure = await PreflightAsync(proposal, cancellationToken);
        if (failure is not null)
        {
            Fail(proposal, actor, failure);
            return;
        }

        var action = proposal.Action;
        var order = await SendAsync(action, cancellationToken);
        proposal.ExecutionOrderId = order.Id;

        if (order.Replayed)
        {
            store.Transition(proposal, new ProposalTransitionRequest(
                ProposalStatus.Executed,
                actor,
                $"Company API already had order {order.Id} for this idempotency key; nothing new was placed.",
                clock.UtcNow));
            audit.Write(proposal.RunId, AuditEventType.ProposalExecutionReplayed, new { proposalId = proposal.Id, order, actor });
            notifications.Add(new NewNotification(
                Severity: "Info",
                BrandId: action.BrandId,
                Title: "Action was already executed",
                Message: $"{action.Type} {action.Amount:N2} {action.Currency} had already been placed (order {order.Id}); nothing new was ordered.",
                ProposalId: proposal.Id,
                RunId: proposal.RunId));
            return;
        }

        store.Transition(proposal, new ProposalTransitionRequest(ProposalStatus.Executed, actor, $"Company API order {order.Id}.", clock.UtcNow));
        audit.Write(proposal.RunId, AuditEventType.ProposalExecuted, new { proposalId = proposal.Id, order, actor });
        notifications.Add(new NewNotification(
            Severity: "Info",
            BrandId: action.BrandId,
            Title: "Action executed",
            Message: $"{action.Type} {action.Amount:N2} {action.Currency} executed (order {order.Id}).",
            ProposalId: proposal.Id,
            RunId: proposal.RunId));
    }

    private async Task<string?> PreflightAsync(Proposal proposal, CancellationToken cancellationToken)
    {
        if (proposal.Status == ProposalStatus.AutoApproved && policyState.Current.KillSwitch)
        {
            return "Kill switch was turned on before execution.";
        }

        try
        {
            var snapshot = await dataReader.GetSnapshotAsync(proposal.Action.BrandId, SystemUser.Id, cancellationToken);
            var available = snapshot.AvailableFor(proposal.Action);
            return proposal.Action.Amount > available
                ? $"Amount {proposal.Action.Amount} now exceeds the available balance {available} {snapshot.Currency}."
                : null;
        }
        catch (ServiceUnavailableException ex)
        {
            return $"Could not re-check the budget: {ex.Message}";
        }
    }

    private Task<PlacedOrder> SendAsync(ProposedAction action, CancellationToken cancellationToken)
    {
        return action.Type switch
        {
            ActionType.TopUp => orderGateway.IncreaseCampaignBudgetAsync(
                action.ToIncreaseBudgetRequest(), action.IdempotencyKey, cancellationToken),
            ActionType.BuyPlacements => orderGateway.OrderPlacementAsync(
                action.ToPlacementOrderRequest(), action.IdempotencyKey, cancellationToken),
            ActionType.SwitchSupplier => orderGateway.SwitchSupplierAsync(
                action.ToSupplierSwitchRequest(), action.IdempotencyKey, cancellationToken),
            _ => throw new ConflictException($"{action.Type} cannot be executed.")
        };
    }

    private void Fail(Proposal proposal, string actor, string reason)
    {
        proposal.FailureReason = reason;
        store.Transition(proposal, new ProposalTransitionRequest(ProposalStatus.Failed, actor, reason, clock.UtcNow));
        audit.Write(proposal.RunId, AuditEventType.ProposalFailed, new { proposalId = proposal.Id, reason });
        notifications.Add(new NewNotification(
            Severity: "Warning",
            BrandId: proposal.Action.BrandId,
            Title: "Action failed",
            Message: reason,
            ProposalId: proposal.Id,
            RunId: proposal.RunId));
    }

    private static string FailureReason(Exception exception)
    {
        return exception switch
        {
            OperationCanceledException =>
                $"Execution did not finish within {ExecutionTimeout.TotalSeconds:0} seconds. The company API may still have placed the order, so check its orders before proposing again.",
            BadGatewayException => exception.Message,
            _ => $"Execution failed: {exception.Message}"
        };
    }
}
