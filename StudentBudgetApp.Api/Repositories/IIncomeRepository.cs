using StudentBudgetApp.Api.Entities;

namespace StudentBudgetApp.Api.Repositories;

public interface IIncomeRepository
{
    Task<List<Income>> GetForMonthAsync(int userId, DateTime month);

    Task<Income?> GetByIdAsync(int userId, int id);

    Task AddAsync(Income income);

    Task SaveAsync();

    Task DeleteAsync(Income income);
}