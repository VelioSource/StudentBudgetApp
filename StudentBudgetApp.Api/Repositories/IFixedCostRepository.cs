using StudentBudgetApp.Api.Entities;

namespace StudentBudgetApp.Api.Repositories;

public interface IFixedCostRepository
{
    Task<List<FixedCost>> GetForMonthAsync(int userId, DateTime month);

    Task<FixedCost?> GetByIdAsync(int userId, int id);

    Task AddAsync(FixedCost fixedCost);

    Task SaveAsync();

    Task DeleteAsync(FixedCost fixedCost);
}