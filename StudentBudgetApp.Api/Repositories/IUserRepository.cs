using StudentBudgetApp.Api.Entities;

namespace StudentBudgetApp.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task AddAsync(User user);
}