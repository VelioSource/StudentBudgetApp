namespace StudentBudgetApp.Api.Entities;

public class FixedCost
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public bool IsRepeating { get; set; }

    public DateTime StartMonth { get; set; }

    public DateTime? EndMonth { get; set; }

    public User? User { get; set; }
}