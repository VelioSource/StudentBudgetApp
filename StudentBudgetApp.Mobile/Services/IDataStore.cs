using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;

namespace StudentBudgetApp.Mobile.Services;

public interface IDataStore
{
    // Returns an error message, or null when it worked
    Task<string?> LoginAsync(string email, string password);
    Task<string?> RegisterAsync(string name, string email, string password);
    Task LogoutAsync();
    Task<bool> IsLoggedInAsync();

    // Returns null when the data could not be loaded
    Task<DashboardData?> GetDashboardAsync();

    Task<List<Expense>> GetExpensesAsync(DateTime month, Category? category);
    Task<Expense?> GetExpenseAsync(int id);

    // Return true when it worked
    Task<bool> AddExpenseAsync(Expense expense);
    Task<bool> UpdateExpenseAsync(Expense expense);
    Task<bool> DeleteExpenseAsync(int id);

    Task<List<BudgetItem>> GetBudgetItemsAsync(bool isIncome, DateTime month);
    Task<BudgetItem?> GetBudgetItemAsync(bool isIncome, int id);

    // Return true when it worked
    Task<bool> AddBudgetItemAsync(BudgetItem item);
    Task<bool> UpdateBudgetItemAsync(BudgetItem item);
    Task<bool> DeleteBudgetItemAsync(BudgetItem item);
}