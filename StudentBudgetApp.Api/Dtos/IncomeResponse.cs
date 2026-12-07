namespace StudentBudgetApp.Api.Dtos;

public class IncomeResponse
{
    public int Id { get; set; }

    public string Source { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime StartMonth { get; set; }

    public DateTime? EndMonth { get; set; }

    public bool IsRepeating { get; set; }
}

public class IncomeListResponse
{
    public decimal Total { get; set; }

    public List<IncomeResponse> Items { get; set; } = new();
}