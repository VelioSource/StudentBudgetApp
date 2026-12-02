namespace StudentBudgetApp.Mobile.Services;

public static class AppDate
{
    // The mock data uses the example from the analysis (Tuesday 13 October 2026).
    // I will Change this to DateTime.Today when the app uses the API.
    public static DateTime Today => new DateTime(2026, 10, 13);

    public static DateTime ThisMonth => new DateTime(Today.Year, Today.Month, 1);
}