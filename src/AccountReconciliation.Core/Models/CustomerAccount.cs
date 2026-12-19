using AccountReconciliation.Core.Enums;

namespace AccountReconciliation.Core.Models;

/// <summary>
/// An immutable snapshot of successfully retrieved customer information.
/// An unprocessed account identifier is not a customer snapshot.
/// </summary>
public sealed class CustomerAccount
{
    public string AccountNumber { get; }
    public AccountStatus Status { get; }
    public int ActiveServiceCount { get; }
    public DateTimeOffset VerifiedAt { get; }

    public CustomerAccount(
        string accountNumber,
        AccountStatus status,
        int activeServiceCount,
        DateTimeOffset verifiedAt)
    {
        AccountNumber = DomainValidation.AccountNumber(
            accountNumber, nameof(accountNumber));

        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(
                nameof(status), "Account status is not supported.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(activeServiceCount);

        Status = status;
        ActiveServiceCount = activeServiceCount;
        VerifiedAt = DomainValidation.Timestamp(
            verifiedAt, nameof(verifiedAt));
    }
}
