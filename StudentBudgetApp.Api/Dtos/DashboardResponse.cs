using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Dtos;

public class DashboardResponse
{
    public BudgetResult Budget { get; set; } = new();

    public List<CategorySpendingResponse> Categories { get; set; } = new();
}

public class CategorySpendingResponse
{
    public Category Category { get; set; }

    public decimal Amount { get; set; }

    public double BarProgress { get; set; }
}