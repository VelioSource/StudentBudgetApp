using StudentBudgetApp.Core;

namespace StudentBudgetApp.Mobile.Models;

public class DashboardData
{
    public BudgetResult Budget { get; set; } = new();

    public List<CategorySpending> Categories { get; set; } = new();
}