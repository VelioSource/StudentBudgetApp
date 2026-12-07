using System.Globalization;

namespace StudentBudgetApp.Api.Helpers;

public static class MonthHelper
{
    // Reads "2026-10" from the URL. No month means the current month.
    public static bool TryParse(string? text, out DateTime month)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            DateTime today = BrusselsClock.Today;
            month = new DateTime(today.Year, today.Month, 1);
            return true;
        }

        return DateTime.TryParseExact(text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out month);
    }

    public static DateTime FirstOfMonth(DateTime date)
    {
        return new DateTime(date.Year, date.Month, 1);
    }
}