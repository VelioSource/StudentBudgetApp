using StudentBudgetApp.Api.Dtos;
using StudentBudgetApp.Core;

namespace StudentBudgetApp.Api.Services;

public interface IExpenseService
{
    // Returns an error message per field. Empty means the expense is valid.
    Dictionary<string, string> Validate(ExpenseRequest request);

    Task<ExpenseListResponse> GetForMonthAsync(int userId, DateTime month, Category? category);

    Task<ExpenseResponse?> GetByIdAsync(int userId, int id);

    Task<ExpenseResponse> CreateAsync(int userId, ExpenseRequest request);

    // Returns null when the expense does not exist or belongs to someone else
    Task<ExpenseResponse?> UpdateAsync(int userId, int id, ExpenseRequest request);

    // Returns false when the expense does not exist or belongs to someone else
    Task<bool> DeleteAsync(int userId, int id);
}