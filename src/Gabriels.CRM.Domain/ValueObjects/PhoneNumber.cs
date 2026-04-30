using System.Text.RegularExpressions;

namespace Gabriels.CRM.Domain.ValueObjects;

public sealed record PhoneNumber
{
    private static readonly Regex PhoneRegex = new(
        @"^\+?[\d\s\-().]{7,20}$",
        RegexOptions.Compiled);

    public string Value { get; }

    private PhoneNumber(string value) => Value = value;

    public static PhoneNumber Create(string value)
    {
        var normalized = Normalize(value);
        if (!PhoneRegex.IsMatch(normalized))
            throw new ArgumentException($"'{value}' is not a valid phone number.", nameof(value));
        return new PhoneNumber(normalized);
    }

    public static PhoneNumber? TryCreate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var normalized = Normalize(value);
        return PhoneRegex.IsMatch(normalized) ? new PhoneNumber(normalized) : null;
    }

    private static string Normalize(string value) => value.Trim();

    public override string ToString() => Value;
    public static implicit operator string(PhoneNumber phone) => phone.Value;
}
