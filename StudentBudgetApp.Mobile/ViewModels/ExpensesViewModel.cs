using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;
using StudentBudgetApp.Mobile.Services;
using StudentBudgetApp.Mobile.Views;

namespace StudentBudgetApp.Mobile.ViewModels;

public partial class ExpensesViewModel : ObservableObject
{
    private readonly IDataStore _dataStore;

    public ExpensesViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public List<string> Categories { get; } = new()
    {
        "All categories", "Groceries", "Housing", "Study", "Leisure", "Transit", "Other"
    };

    public ObservableCollection<Expense> Expenses { get; } = new();

    public DateTime MaxDate => AppDate.Today;

    [ObservableProperty]
    private DateTime selectedMonth = AppDate.Today;

    [ObservableProperty]
    private string? selectedCategory = "All categories";

    [ObservableProperty]
    private decimal total;

    [ObservableProperty]
    private bool isEmpty;

    // Reload the list when a filter changes
    partial void OnSelectedMonthChanged(DateTime value)
    {
        LoadCommand.Execute(null);
    }

    partial void OnSelectedCategoryChanged(string? value)
    {
        LoadCommand.Execute(null);
    }

    [RelayCommand]
    private async Task Load()
    {
        Category? category = null;

        if (SelectedCategory != null && SelectedCategory != "All categories")
        {
            category = Enum.Parse<Category>(SelectedCategory);
        }

        List<Expense> expenses = await _dataStore.GetExpensesAsync(SelectedMonth, category);

        Expenses.Clear();
        foreach (Expense expense in expenses)
        {
            Expenses.Add(expense);
        }

        Total = expenses.Sum(e => e.Amount);
        IsEmpty = expenses.Count == 0;
    }

    [RelayCommand]
    private async Task AddExpense()
    {
        await Shell.Current.GoToAsync(nameof(AddExpensePage));
    }

    [RelayCommand]
    private async Task EditExpense(Expense expense)
    {
        await Shell.Current.GoToAsync($"{nameof(AddExpensePage)}?id={expense.Id}");
    }

    [RelayCommand]
    private async Task DeleteExpense(Expense expense)
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Delete expense",
            $"Delete this {expense.Category} expense of {expense.Amount:F2} EUR?",
            "Delete",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        await _dataStore.DeleteExpenseAsync(expense.Id);
        await Load();
    }
}