using AccountReconciliation.Core.Enums;
using AccountReconciliation.Core.Models;
using Xunit;

namespace AccountReconciliation.Core.Tests.Models;

public sealed class ReconciliationResultTests
{
    private static readonly DateTimeOffset EvaluatedAt =
        new(2026, 12, 19, 12, 5, 0, TimeSpan.FromHours(-6));

    [Fact]
    public void Constructor_PreservesRecommendationAndStoresUtcTimestamp()
    {
        var result = new ReconciliationResult(
            "00012345",
            ReconciliationAction.CompleteTasks,
            "Synthetic account meets configured criteria.",
            EvaluatedAt,
            requiresReview: false);

        Assert.Equal("00012345", result.AccountNumber);
        Assert.Equal(ReconciliationAction.CompleteTasks, result.ProposedAction);
        Assert.Equal("Synthetic account meets configured criteria.", result.Reason);
        Assert.Equal(EvaluatedAt, result.EvaluatedAt);
        Assert.Equal(TimeSpan.Zero, result.EvaluatedAt.Offset);
        Assert.False(result.RequiresReview);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData(" TEST-001")]
    [InlineData("TEST-001 ")]
    public void Constructor_RejectsInvalidIdentifier(string? accountNumber)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new ReconciliationResult(
                accountNumber!,
                ReconciliationAction.ManualReview,
                "Review required.",
                EvaluatedAt));

        Assert.Equal("accountNumber", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Constructor_RejectsMissingReason(string? reason)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new ReconciliationResult(
                "TEST-001",
                ReconciliationAction.ManualReview,
                reason!,
                EvaluatedAt));

        Assert.Equal("reason", exception.ParamName);
    }

    [Theory]
    [InlineData(ReconciliationAction.ManualReview)]
    [InlineData(ReconciliationAction.CompleteTasks)]
    [InlineData(ReconciliationAction.CancelOrder)]
    public void Constructor_RequiresReviewByDefault(ReconciliationAction action)
    {
        var result = new ReconciliationResult(
            "TEST-001", action, "Synthetic recommendation.", EvaluatedAt);

        Assert.True(result.RequiresReview);
    }

    [Theory]
    [InlineData(ReconciliationAction.ManualReview)]
    [InlineData(ReconciliationAction.CancelOrder)]
    public void Constructor_CannotSuppressRequiredReview(ReconciliationAction action)
    {
        var result = new ReconciliationResult(
            "TEST-001",
            action,
            "Synthetic recommendation.",
            EvaluatedAt,
            requiresReview: false);

        Assert.True(result.RequiresReview);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(999)]
    public void Constructor_RejectsUndefinedAction(int rawAction)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ReconciliationResult(
                "TEST-001",
                (ReconciliationAction)rawAction,
                "Synthetic recommendation.",
                EvaluatedAt));

        Assert.Equal("proposedAction", exception.ParamName);
    }

    [Fact]
    public void Constructor_RejectsMissingEvaluationTimestamp()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new ReconciliationResult(
                "TEST-001",
                ReconciliationAction.ManualReview,
                "Review required.",
                default));

        Assert.Equal("evaluatedAt", exception.ParamName);
    }

    [Fact]
    public void DefaultAction_IsManualReview()
    {
        Assert.Equal(ReconciliationAction.ManualReview, default(ReconciliationAction));
    }
}
