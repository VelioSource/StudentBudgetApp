using StudentBudgetApp.Api.Entities;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Repositories;

public interface IExpenseRepository
{
    Task<List<Expense>> GetForMonthAsync(int userId, DateTime month, Category? category);

    Task<Expense?> GetByIdAsync(int userId, int id);

    Task AddAsync(Expense expense);

    Task SaveAsync();

    Task DeleteAsync(Expense expense);
}