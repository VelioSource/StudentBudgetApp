using StudentBudgetApp.Core;

namespace StudentBudgetApp.Mobile.Models;

public class Expense
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public Category Category { get; set; }

    public DateTime Date { get; set; }

    public string Note { get; set; } = string.Empty;
}