using AccountReconciliation.Core.Enums;
using AccountReconciliation.Core.Models;
using Xunit;

namespace AccountReconciliation.Core.Tests.Models;

public sealed class CustomerAccountTests
{
    private static readonly DateTimeOffset VerifiedAt =
        new(2026, 12, 19, 12, 0, 0, TimeSpan.FromHours(-6));

    [Fact]
    public void Constructor_PreservesIdentifierAndStoresSnapshot()
    {
        var account = new CustomerAccount(
            "00012345", AccountStatus.Active, 2, VerifiedAt);

        Assert.Equal("00012345", account.AccountNumber);
        Assert.Equal(AccountStatus.Active, account.Status);
        Assert.Equal(2, account.ActiveServiceCount);
        Assert.Equal(VerifiedAt, account.VerifiedAt);
        Assert.Equal(TimeSpan.Zero, account.VerifiedAt.Offset);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData(" 00012345")]
    [InlineData("00012345 ")]
    public void Constructor_RejectsInvalidIdentifier(string? accountNumber)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() =>
            new CustomerAccount(
                accountNumber!, AccountStatus.Active, 1, VerifiedAt));

        Assert.Equal("accountNumber", exception.ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Constructor_RejectsNegativeServiceCount(int serviceCount)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CustomerAccount(
                "TEST-001", AccountStatus.Active, serviceCount, VerifiedAt));

        Assert.Equal("activeServiceCount", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void Constructor_AcceptsNonnegativeServiceCount(int serviceCount)
    {
        var account = new CustomerAccount(
            "TEST-001", AccountStatus.Active, serviceCount, VerifiedAt);

        Assert.Equal(serviceCount, account.ActiveServiceCount);
    }

    [Theory]
    [InlineData(AccountStatus.Unknown)]
    [InlineData(AccountStatus.Active)]
    [InlineData(AccountStatus.Cancelled)]
    [InlineData(AccountStatus.Reserved)]
    [InlineData(AccountStatus.Inactive)]
    public void Constructor_AcceptsDefinedStatus(AccountStatus status)
    {
        var account = new CustomerAccount("TEST-001", status, 0, VerifiedAt);

        Assert.Equal(status, account.Status);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(999)]
    public void Constructor_RejectsUndefinedStatus(int rawStatus)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CustomerAccount(
                "TEST-001", (AccountStatus)rawStatus, 0, VerifiedAt));

        Assert.Equal("status", exception.ParamName);
    }

    [Fact]
    public void Constructor_RejectsMissingVerificationTimestamp()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CustomerAccount("TEST-001", AccountStatus.Unknown, 0, default));

        Assert.Equal("verifiedAt", exception.ParamName);
    }

    [Fact]
    public void DefaultStatus_IsUnknown()
    {
        Assert.Equal(AccountStatus.Unknown, default(AccountStatus));
    }
}
