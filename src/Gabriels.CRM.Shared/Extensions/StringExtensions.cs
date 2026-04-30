using System.Text.RegularExpressions;

namespace Gabriels.CRM.Shared.Extensions;

public static class StringExtensions
{
    public static bool IsNullOrEmpty([System.Diagnostics.CodeAnalysis.NotNullWhen(false)] this string? value) =>
        string.IsNullOrEmpty(value);

    public static bool HasValue([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] this string? value) =>
        !string.IsNullOrWhiteSpace(value);

    public static string OrEmpty(this string? value) => value ?? string.Empty;

    public static string Truncate(this string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];

    public static bool MatchesPattern(this string value, string regexPattern) =>
        string.IsNullOrEmpty(regexPattern) || Regex.IsMatch(value, regexPattern, RegexOptions.IgnoreCase);

    public static string ToSafeFileName(this string value) =>
        Regex.Replace(value, @"[^a-zA-Z0-9_\-.]", "_");

    public static T? ToEnum<T>(this string value) where T : struct, Enum =>
        Enum.TryParse<T>(value, ignoreCase: true, out var result) ? result : null;
}
