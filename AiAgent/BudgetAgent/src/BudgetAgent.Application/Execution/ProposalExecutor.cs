using System.Data;
using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Mapping;
using BudgetAgent.Application.Models.Execution;
using BudgetAgent.Application.Policy;
using BudgetAgent.Application.Repositories;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;
using BudgetAgent.Domain.Entities;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.Logging;

namespace BudgetAgent.Application.Execution;

public class ProposalExecutor(
    IUnitOfWork unitOfWork,
    IProposalRepository proposals,
    ICompanyOrderGateway orderGateway,
    IBudgetDataReader dataReader,
    IPolicyState policyState,
    INotificationRepository notifications,
    IAuditLog audit,
    ITimeProvider clock,
    ILogger<ProposalExecutor> logger) : IProposalExecutor
{
    private const int MaxReasonLength = 2000;

    private static readonly TimeSpan ExecutionTimeout = TimeSpan.FromSeconds(60);

    // Deliberately not tied to the caller's request: once an order may be placed, its outcome must be recorded even if the client disconnects.
    public async Task<Proposal> ExecuteAsync(Proposal proposal, string actor)
    {
        if (proposal.Status == ProposalStatus.Executed)
        {
            return proposal;
        }

        if (proposal.Status is not (ProposalStatus.Accepted or ProposalStatus.AutoApproved))
        {
            throw new ConflictException($"Proposal '{proposal.Id}' is {proposal.Status} and cannot be executed.");
        }

        using var timeout = new CancellationTokenSource(ExecutionTimeout);
        try
        {
            // A transaction-scoped advisory lock serializes executions per brand across instances; it is released on commit or rollback.
            await using var transaction = await unitOfWork.BeginTransactionAsync(IsolationLevel.ReadCommitted, timeout.Token);
            await proposals.LockBrandForExecutionAsync(proposal.BrandId, timeout.Token);
            await ExecuteExclusiveAsync(proposal, actor, timeout.Token);
            await transaction.CommitAsync(CancellationToken.None);
            return proposal;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Execution of proposal {ProposalId} failed", proposal.Id);
            return await RecordUnfinishedExecutionAsync(proposal, actor, ex);
        }
    }

    // The transaction rolled back, so only the stored proposal says whether an outcome was saved; the in-memory one may already claim Executed.
    private async Task<Proposal> RecordUnfinishedExecutionAsync(Proposal proposal, string actor, Exception error)
    {
        var placedOrderId = proposal.ExecutionOrderId;
        try
        {
            unitOfWork.DiscardChanges();
            var stored = await proposals.GetByIdAsync(proposal.Id, CancellationToken.None)
                ?? throw new NotFoundException($"Proposal '{proposal.Id}' was not found.");

            if (stored.Status is not (ProposalStatus.Accepted or ProposalStatus.AutoApproved))
            {
                return stored;
            }

            if (placedOrderId is { } orderId)
            {
                await MarkExecutedAsync(stored, actor, orderId, replayed: false);
            }
            else
            {
                await FailAsync(stored, actor, FailureReason(error));
            }

            return stored;
        }
        catch (Exception recordError)
        {
            logger.LogError(recordError, "Could not record the outcome of proposal {ProposalId}", proposal.Id);
            return proposal;
        }
    }

    private async Task ExecuteExclusiveAsync(Proposal proposal, string actor, CancellationToken cancellationToken)
    {
        var failure = await PreflightAsync(proposal, cancellationToken);
        if (failure is not null)
        {
            await FailAsync(proposal, actor, failure);
            return;
        }

        var order = await SendAsync(proposal.ToProposedAction(), cancellationToken);
        await MarkExecutedAsync(proposal, actor, order.Id, order.Replayed);
    }

    private async Task MarkExecutedAsync(Proposal proposal, string actor, int orderId, bool replayed)
    {
        proposal.ExecutionOrderId = orderId;
        var summary = $"{proposal.ActionType} {proposal.Amount:N2} {proposal.Currency}";
        var reason = replayed
            ? $"Company API already had order {orderId} for this idempotency key; nothing new was placed."
            : $"Company API order {orderId}.";
        var (title, message) = replayed
            ? ("Action was already executed", $"{summary} had already been placed (order {orderId}); nothing new was ordered.")
            : ("Action executed", $"{summary} executed (order {orderId}).");

        proposal.TransitionTo(new ProposalTransitionRequest(ProposalStatus.Executed, actor, reason, clock.UtcNow));
        notifications.Add(proposal.ToNotification(NotificationSeverity.Info, title, message, clock.UtcNow));
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        var eventType = replayed ? AuditEventType.ProposalExecutionReplayed : AuditEventType.ProposalExecuted;
        audit.Write(proposal.RunId, eventType, new { proposalId = proposal.Id, orderId, actor });
    }

    private async Task<string?> PreflightAsync(Proposal proposal, CancellationToken cancellationToken)
    {
        if (proposal.Status == ProposalStatus.AutoApproved && policyState.Current.KillSwitch)
        {
            return "Kill switch was turned on before execution.";
        }

        try
        {
            var snapshot = await dataReader.GetSnapshotAsync(proposal.BrandId, SystemUser.Id, cancellationToken);
            var available = snapshot.AvailableFor(proposal.ToProposedAction());
            return proposal.Amount > available
                ? $"Amount {proposal.Amount} now exceeds the available balance {available} {snapshot.Currency}."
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

    private async Task FailAsync(Proposal proposal, string actor, string failure)
    {
        // An upstream error can carry a whole HTML page; it must fit the reason and message columns or the failure itself cannot be saved.
        var reason = failure.Length <= MaxReasonLength ? failure : failure[..MaxReasonLength];
        proposal.FailureReason = reason;
        proposal.TransitionTo(new ProposalTransitionRequest(ProposalStatus.Failed, actor, reason, clock.UtcNow));
        notifications.Add(proposal.ToNotification(NotificationSeverity.Warning, "Action failed", reason, clock.UtcNow));
        await unitOfWork.SaveChangesAsync(CancellationToken.None);
        audit.Write(proposal.RunId, AuditEventType.ProposalFailed, new { proposalId = proposal.Id, reason });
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
