namespace StudentBudgetApp.Api.Entities;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public List<Income> Incomes { get; set; } = new();
    public List<FixedCost> FixedCosts { get; set; } = new();
    public List<Expense> Expenses { get; set; } = new();
}