namespace StudentBudgetApp.Api.Dtos;

public class FixedCostResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime StartMonth { get; set; }

    public DateTime? EndMonth { get; set; }

    public bool IsRepeating { get; set; }
}

public class FixedCostListResponse
{
    public decimal Total { get; set; }

    public List<FixedCostResponse> Items { get; set; } = new();
}