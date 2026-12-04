using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Dtos;

public class ExpenseListResponse
{
    public decimal Total { get; set; }

    public List<CategoryTotalResponse> PerCategory { get; set; } = new();

    public List<ExpenseResponse> Items { get; set; } = new();
}

public class CategoryTotalResponse
{
    public Category Category { get; set; }

    public decimal Amount { get; set; }
}