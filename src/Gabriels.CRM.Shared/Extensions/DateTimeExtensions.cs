namespace Gabriels.CRM.Shared.Extensions;

public static class DateTimeExtensions
{
    public static DateTime ToEasternTime(this DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(
            utc,
            TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));

    public static bool IsWeekend(this DateTime date) =>
        date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    public static DateTime StartOfDay(this DateTime date) =>
        new(date.Year, date.Month, date.Day, 0, 0, 0, date.Kind);

    public static DateTime EndOfDay(this DateTime date) =>
        new(date.Year, date.Month, date.Day, 23, 59, 59, date.Kind);

    public static string ToElasticsearchFormat(this DateTime date) =>
        date.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'");

    public static DateTimeOffset ToDateTimeOffset(this DateTime date, string timeZoneId = "Eastern Standard Time")
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        return new DateTimeOffset(date, tz.GetUtcOffset(date));
    }
}
