using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Entities;

public class Expense
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public decimal Amount { get; set; }

    public Category Category { get; set; }

    public DateTime Date { get; set; }

    public string? Note { get; set; }

    public User? User { get; set; }
}