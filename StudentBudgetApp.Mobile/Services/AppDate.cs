namespace StudentBudgetApp.Mobile.Services;

public static class AppDate
{
    public static DateTime Today => DateTime.Today;

    public static DateTime ThisMonth => new DateTime(Today.Year, Today.Month, 1);
}