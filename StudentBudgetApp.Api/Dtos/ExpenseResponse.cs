using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Dtos;

public class ExpenseResponse
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public Category Category { get; set; }

    public DateTime Date { get; set; }

    public string? Note { get; set; }
}