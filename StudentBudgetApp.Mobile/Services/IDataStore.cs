using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;

namespace StudentBudgetApp.Mobile.Services;

public interface IDataStore
{
    Task<DashboardData> GetDashboardAsync();

    Task<List<Expense>> GetExpensesAsync(DateTime month, Category? category);
    Task<Expense?> GetExpenseAsync(int id);
    Task AddExpenseAsync(Expense expense);
    Task UpdateExpenseAsync(Expense expense);
    Task DeleteExpenseAsync(int id);

    Task<List<BudgetItem>> GetBudgetItemsAsync(bool isIncome, DateTime month);
    Task<BudgetItem?> GetBudgetItemAsync(int id);
    Task AddBudgetItemAsync(BudgetItem item);
    Task UpdateBudgetItemAsync(BudgetItem item);
    Task DeleteBudgetItemAsync(int id);
}