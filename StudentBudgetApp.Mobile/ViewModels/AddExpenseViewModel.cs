using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;
using StudentBudgetApp.Mobile.Services;

namespace StudentBudgetApp.Mobile.ViewModels;

public partial class AddExpenseViewModel : ObservableObject, IQueryAttributable
{
    private readonly IDataStore _dataStore;

    // 0 when adding a new expense, the id of the expense when editing
    private int _expenseId;

    public AddExpenseViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public DateTime MaxDate => AppDate.Today;

    [ObservableProperty]
    private string pageTitle = "Add expense";

    [ObservableProperty]
    private string amountText = "";

    [ObservableProperty]
    private string? selectedCategory;

    [ObservableProperty]
    private DateTime date = AppDate.Today;

    [ObservableProperty]
    private string note = "";

    [ObservableProperty]
    private string amountError = "";

    [ObservableProperty]
    private string categoryError = "";

    [ObservableProperty]
    private string dateError = "";

    // Called by Shell when the page is opened with ?id=...
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.ContainsKey("id"))
        {
            return;
        }

        _expenseId = int.Parse(query["id"].ToString()!);

        Expense? expense = await _dataStore.GetExpenseAsync(_expenseId);

        if (expense == null)
        {
            return;
        }

        PageTitle = "Edit expense";
        AmountText = expense.Amount.ToString("F2", CultureInfo.InvariantCulture);
        SelectedCategory = expense.Category.ToString();
        Date = expense.Date;
        Note = expense.Note;
    }

    [RelayCommand]
    private void SelectCategory(string category)
    {
        SelectedCategory = category;
        CategoryError = "";
    }

    [RelayCommand]
    private async Task Save()
    {
        AmountError = "";
        CategoryError = "";
        DateError = "";

        bool isValid = true;

        if (!BudgetValidator.TryParseAmount(AmountText, out decimal amount))
        {
            AmountError = BudgetValidator.AmountError;
            isValid = false;
        }

        if (SelectedCategory == null)
        {
            CategoryError = "Choose a category.";
            isValid = false;
        }

        if (Date.Date > AppDate.Today)
        {
            DateError = "The date cannot be in the future.";
            isValid = false;
        }

        if (!isValid)
        {
            return;
        }

        Expense expense = new Expense
        {
            Id = _expenseId,
            Amount = amount,
            Category = Enum.Parse<Category>(SelectedCategory!),
            Date = Date.Date,
            Note = (Note ?? "").Trim()
        };

        if (_expenseId == 0)
        {
            await _dataStore.AddExpenseAsync(expense);
            await Shell.Current.DisplayAlert("Expense saved", "The expense was added to the mock data.", "OK");
        }
        else
        {
            await _dataStore.UpdateExpenseAsync(expense);
            await Shell.Current.DisplayAlert("Expense updated", "Your changes were saved in the mock data.", "OK");
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task Cancel()
    {
        await Shell.Current.GoToAsync("..");
    }
}