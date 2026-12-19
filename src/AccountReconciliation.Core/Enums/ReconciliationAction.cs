namespace AccountReconciliation.Core.Enums;

/// <summary>A proposed action; never authorization to execute it.</summary>
public enum ReconciliationAction
{
    ManualReview = 0,
    CompleteTasks = 1,
    CancelOrder = 2
}
