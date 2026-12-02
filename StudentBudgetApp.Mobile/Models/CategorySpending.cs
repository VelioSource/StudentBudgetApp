using StudentBudgetApp.Core;

namespace StudentBudgetApp.Mobile.Models;

public class CategorySpending
{
    public Category Category { get; set; }

    public decimal Amount { get; set; }

    // Length of the bar on the dashboard, from 0 to 1
    public double BarProgress { get; set; }
}