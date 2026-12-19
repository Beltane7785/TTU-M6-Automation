using AccountReconciliation.Core.Enums;

namespace AccountReconciliation.Core.Models;

/// <summary>
/// An immutable recommendation. It does not represent an order action,
/// completion result, or authorization to modify an external system.
/// </summary>
public sealed class ReconciliationResult
{
    public string AccountNumber { get; }
    public ReconciliationAction ProposedAction { get; }
    public string Reason { get; }
    public DateTimeOffset EvaluatedAt { get; }
    public bool RequiresReview { get; }

    public ReconciliationResult(
        string accountNumber,
        ReconciliationAction proposedAction,
        string reason,
        DateTimeOffset evaluatedAt,
        bool requiresReview = true)
    {
        AccountNumber = DomainValidation.AccountNumber(
            accountNumber, nameof(accountNumber));

        if (!Enum.IsDefined(proposedAction))
        {
            throw new ArgumentOutOfRangeException(
                nameof(proposedAction), "Reconciliation action is not supported.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        ProposedAction = proposedAction;
        Reason = reason;
        EvaluatedAt = DomainValidation.Timestamp(
            evaluatedAt, nameof(evaluatedAt));

        // Conservative prototype policy: review and cancellation candidates
        // must never lose their review requirement, even if false is supplied.
        // A false review flag does not authorize execution of any action.
        RequiresReview = requiresReview
            || proposedAction == ReconciliationAction.ManualReview
            || proposedAction == ReconciliationAction.CancelOrder;
    }
}
