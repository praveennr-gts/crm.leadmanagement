using System.Text.RegularExpressions;

namespace Gabriels.CRM.Domain.ValueObjects;

public sealed record Email
{
    private static readonly Regex EmailRegex = new(
        @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty.", nameof(value));
        if (!EmailRegex.IsMatch(value))
            throw new ArgumentException($"'{value}' is not a valid email address.", nameof(value));
        return new Email(value.ToLowerInvariant());
    }

    public static Email? TryCreate(string? value) =>
        !string.IsNullOrWhiteSpace(value) && EmailRegex.IsMatch(value)
            ? new Email(value.ToLowerInvariant())
            : null;

    public override string ToString() => Value;
    public static implicit operator string(Email email) => email.Value;
}
