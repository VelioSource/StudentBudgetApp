using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;

namespace StudentBudgetApp.Mobile.Services;

public class MockDataStore : IDataStore
{
    private readonly List<Expense> _expenses = new();
    private readonly List<BudgetItem> _budgetItems = new();
    private int _nextId = 1;

    public MockDataStore()
    {
        DateTime september = new DateTime(2026, 9, 1);
        DateTime october = new DateTime(2026, 10, 1);

        // Example from the analysis: income 950, fixed costs 510
        AddItem(true, "Allowance", 600.00m, true, september);
        AddItem(true, "Student job", 350.00m, false, october);
        AddItem(false, "Rent", 450.00m, true, september);
        AddItem(false, "Transport pass", 35.00m, true, september);
        AddItem(false, "Phone", 15.00m, true, september);
        AddItem(false, "Streaming", 10.00m, true, september);

        // 190.00 from 1 to 12 October and a coffee of 4.50 on 13 October
        AddExpense(28.40m, Category.Groceries, new DateTime(2026, 10, 2), "Supermarket");
        AddExpense(12.00m, Category.Leisure, new DateTime(2026, 10, 3), "Cinema");
        AddExpense(25.00m, Category.Transit, new DateTime(2026, 10, 4), "Train ticket");
        AddExpense(31.10m, Category.Groceries, new DateTime(2026, 10, 6), "Supermarket");
        AddExpense(16.00m, Category.Study, new DateTime(2026, 10, 7), "Printing");
        AddExpense(35.00m, Category.Leisure, new DateTime(2026, 10, 9), "Night out");
        AddExpense(32.50m, Category.Groceries, new DateTime(2026, 10, 10), "Market");
        AddExpense(10.00m, Category.Leisure, new DateTime(2026, 10, 11), "Takeout");
        AddExpense(4.50m, Category.Leisure, new DateTime(2026, 10, 13), "Coffee");
        AddExpense(40.00m, Category.Groceries, new DateTime(2026, 9, 20), "Supermarket");
    }

    // The mock store does not need a login
    public Task<string?> LoginAsync(string email, string password)
    {
        return Task.FromResult<string?>(null);
    }

    public Task<string?> RegisterAsync(string name, string email, string password)
    {
        return Task.FromResult<string?>(null);
    }

    public Task LogoutAsync()
    {
        return Task.CompletedTask;
    }

    public Task<bool> IsLoggedInAsync()
    {
        return Task.FromResult(true);
    }

    public Task<DashboardData?> GetDashboardAsync()
    {
        DateTime today = AppDate.Today;

        decimal income = GetItemsForMonth(true, today).Sum(item => item.Amount);
        decimal fixedCosts = GetItemsForMonth(false, today).Sum(item => item.Amount);

        List<Expense> monthExpenses = _expenses
            .Where(e => e.Date.Year == today.Year && e.Date.Month == today.Month)
            .ToList();

        decimal spentBeforeToday = monthExpenses.Where(e => e.Date.Date < today).Sum(e => e.Amount);
        decimal spentToday = monthExpenses.Where(e => e.Date.Date == today).Sum(e => e.Amount);

        DashboardData dashboard = new DashboardData();
        dashboard.Budget = BudgetCalculator.Calculate(income, fixedCosts, spentBeforeToday, spentToday, today);

        List<CategorySpending> categories = monthExpenses
            .GroupBy(e => e.Category)
            .Select(group => new CategorySpending
            {
                Category = group.Key,
                Amount = group.Sum(e => e.Amount)
            })
            .OrderByDescending(c => c.Amount)
            .ToList();

        if (categories.Count > 0)
        {
            decimal highest = categories[0].Amount;

            foreach (CategorySpending category in categories)
            {
                category.BarProgress = (double)(category.Amount / highest);
            }
        }

        dashboard.Categories = categories;

        return Task.FromResult<DashboardData?>(dashboard);
    }

    public Task<List<Expense>> GetExpensesAsync(DateTime month, Category? category)
    {
        List<Expense> result = _expenses
            .Where(e => e.Date.Year == month.Year && e.Date.Month == month.Month)
            .Where(e => category == null || e.Category == category)
            .OrderByDescending(e => e.Date)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<Expense?> GetExpenseAsync(int id)
    {
        Expense? expense = _expenses.FirstOrDefault(e => e.Id == id);
        return Task.FromResult(expense);
    }

    public Task<bool> AddExpenseAsync(Expense expense)
    {
        expense.Id = _nextId++;
        _expenses.Add(expense);
        return Task.FromResult(true);
    }

    public Task<bool> UpdateExpenseAsync(Expense expense)
    {
        int index = _expenses.FindIndex(e => e.Id == expense.Id);

        if (index >= 0)
        {
            _expenses[index] = expense;
        }

        return Task.FromResult(true);
    }

    public Task<bool> DeleteExpenseAsync(int id)
    {
        _expenses.RemoveAll(e => e.Id == id);
        return Task.FromResult(true);
    }

    public Task<List<BudgetItem>> GetBudgetItemsAsync(bool isIncome, DateTime month)
    {
        return Task.FromResult(GetItemsForMonth(isIncome, month));
    }

    public Task<BudgetItem?> GetBudgetItemAsync(bool isIncome, int id)
    {
        BudgetItem? item = _budgetItems.FirstOrDefault(i => i.Id == id && i.IsIncome == isIncome);
        return Task.FromResult(item);
    }

    public Task<bool> AddBudgetItemAsync(BudgetItem item)
    {
        item.Id = _nextId++;
        _budgetItems.Add(item);
        return Task.FromResult(true);
    }

    public Task<bool> UpdateBudgetItemAsync(BudgetItem item)
    {
        BudgetItem? oldItem = _budgetItems.FirstOrDefault(i => i.Id == item.Id);

        if (oldItem == null)
        {
            return Task.FromResult(false);
        }

        DateTime thisMonth = AppDate.ThisMonth;

        // BR-13: a repeating item from an earlier month keeps its old values in the earlier months.
        // The old item stops last month and a new item starts this month.
        if (oldItem.IsRepeating && oldItem.StartMonth < thisMonth)
        {
            if (item.StartMonth < thisMonth)
            {
                item.StartMonth = thisMonth;
            }

            oldItem.EndMonth = item.StartMonth.AddMonths(-1);

            item.Id = _nextId++;
            _budgetItems.Insert(_budgetItems.IndexOf(oldItem) + 1, item);
        }
        else
        {
            oldItem.Name = item.Name;
            oldItem.Amount = item.Amount;
            oldItem.IsRepeating = item.IsRepeating;
            oldItem.StartMonth = item.StartMonth;
        }

        return Task.FromResult(true);
    }

    public Task<bool> DeleteBudgetItemAsync(BudgetItem item)
    {
        BudgetItem? existing = _budgetItems.FirstOrDefault(i => i.Id == item.Id);

        if (existing == null)
        {
            return Task.FromResult(false);
        }

        DateTime thisMonth = AppDate.ThisMonth;

        // BR-13: earlier months keep the item
        if (existing.IsRepeating && existing.StartMonth < thisMonth)
        {
            existing.EndMonth = thisMonth.AddMonths(-1);
        }
        else
        {
            _budgetItems.Remove(existing);
        }

        return Task.FromResult(true);
    }

    private List<BudgetItem> GetItemsForMonth(bool isIncome, DateTime month)
    {
        return _budgetItems
            .Where(i => i.IsIncome == isIncome)
            .Where(i => BudgetCalculator.CountsInMonth(i.StartMonth, i.EndMonth, i.IsRepeating, month))
            .ToList();
    }

    private void AddItem(bool isIncome, string name, decimal amount, bool isRepeating, DateTime startMonth)
    {
        _budgetItems.Add(new BudgetItem
        {
            Id = _nextId++,
            IsIncome = isIncome,
            Name = name,
            Amount = amount,
            IsRepeating = isRepeating,
            StartMonth = startMonth
        });
    }

    private void AddExpense(decimal amount, Category category, DateTime date, string note)
    {
        _expenses.Add(new Expense
        {
            Id = _nextId++,
            Amount = amount,
            Category = category,
            Date = date,
            Note = note
        });
    }
}