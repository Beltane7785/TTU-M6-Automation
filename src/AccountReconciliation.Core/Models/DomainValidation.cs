namespace AccountReconciliation.Core.Models;

/// <summary>Shared validation rules for immutable domain models.</summary>
internal static class DomainValidation
{
    public static string AccountNumber(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);

        // Account identifiers are opaque. Do not alter significant characters
        // or silently normalize a potentially incorrect lookup result.
        if (!string.Equals(value, value.Trim(), StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "Account number cannot have surrounding whitespace.",
                parameterName);
        }

        return value;
    }

    public static DateTimeOffset Timestamp(
        DateTimeOffset value,
        string parameterName)
    {
        if (value == default)
        {
            throw new ArgumentOutOfRangeException(
                parameterName, "A timestamp must be supplied.");
        }

        // UTC makes timestamps consistent in storage and audit records.
        return value.ToUniversalTime();
    }
}
