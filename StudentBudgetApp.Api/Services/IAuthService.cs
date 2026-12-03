using StudentBudgetApp.Api.Dtos;

namespace StudentBudgetApp.Api.Services;

public interface IAuthService
{
    // Returns null when the email is already registered
    Task<UserResponse?> RegisterAsync(RegisterRequest request);

    // Returns null when the email or password is wrong
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}