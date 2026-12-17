using System.Globalization;

namespace ElModkhom.Web.Services;

public static class Format
{
    /// <summary>Always "38.00 TND", whatever the Windows language is.</summary>
    public static string Tnd(this decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture) + " TND";

    /// <summary>Database dates are UTC; shown in the server's local time, month names in the UI language.</summary>
    public static string When(this DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd MMM yyyy, HH:mm", CultureInfo.CurrentUICulture);

    public static string DayOnly(this DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd MMM yyyy", CultureInfo.CurrentUICulture);

    public static string Stars(int rating) => new string('★', Math.Clamp(rating, 0, 5)) + new string('☆', 5 - Math.Clamp(rating, 0, 5));
}
