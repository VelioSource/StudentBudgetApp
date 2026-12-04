namespace StudentBudgetApp.Api.Helpers;

// Analysis section 9: the current date comes from the server clock, Europe/Brussels time
public static class BrusselsClock
{
    private static readonly TimeZoneInfo Brussels = TimeZoneInfo.FindSystemTimeZoneById("Europe/Brussels");

    public static DateTime Today => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Brussels).Date;
}