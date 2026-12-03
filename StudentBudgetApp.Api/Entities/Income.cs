namespace StudentBudgetApp.Api.Entities;

public class Income
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Source { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public bool IsRepeating { get; set; }

    public DateTime StartMonth { get; set; }

    public DateTime? EndMonth { get; set; }

    public User? User { get; set; }
}