namespace StudentBudgetApp.Api.Dtos;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public string Name { get; set; } = string.Empty;
}