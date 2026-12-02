namespace StudentBudgetApp.Core;

public class BudgetResult
{
    public decimal Income { get; set; }
    public decimal FixedCosts { get; set; }
    public decimal Disposable { get; set; }
    public decimal Spent { get; set; }
    public decimal Remaining { get; set; }
    public decimal DailyLimit { get; set; }
    public decimal LeftToday { get; set; }
    public decimal WeeklyLimit { get; set; }
    public decimal MonthUsed { get; set; }
    public string MonthStatus { get; set; } = "";
    public string TodayStatus { get; set; } = "";
    public string Message { get; set; } = "";
}