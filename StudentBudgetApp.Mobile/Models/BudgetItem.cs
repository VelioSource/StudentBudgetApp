namespace StudentBudgetApp.Mobile.Models;

public class BudgetItem
{
    public int Id { get; set; }

    // true = income, false = fixed cost
    public bool IsIncome { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public bool IsRepeating { get; set; }

    public DateTime StartMonth { get; set; }

    // Last month a repeating item counts in. null = no end.
    public DateTime? EndMonth { get; set; }

    public string RepeatText => IsRepeating ? "repeats" : "one-off";
}