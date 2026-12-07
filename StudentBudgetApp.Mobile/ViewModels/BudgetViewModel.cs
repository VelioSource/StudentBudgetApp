using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentBudgetApp.Mobile.Models;
using StudentBudgetApp.Mobile.Services;
using StudentBudgetApp.Mobile.Views;

namespace StudentBudgetApp.Mobile.ViewModels;

public partial class BudgetViewModel : ObservableObject
{
    private readonly IDataStore _dataStore;

    public BudgetViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public string MonthTitle => "Budget - " + AppDate.Today.ToString("MMM yyyy", CultureInfo.InvariantCulture);

    public ObservableCollection<BudgetItem> Incomes { get; } = new();

    public ObservableCollection<BudgetItem> FixedCosts { get; } = new();

    [ObservableProperty]
    private decimal totalIncome;

    [ObservableProperty]
    private decimal totalFixedCosts;

    [ObservableProperty]
    private decimal disposableBudget;

    [RelayCommand]
    private async Task Load()
    {
        List<BudgetItem> incomes = await _dataStore.GetBudgetItemsAsync(true, AppDate.ThisMonth);
        List<BudgetItem> fixedCosts = await _dataStore.GetBudgetItemsAsync(false, AppDate.ThisMonth);

        Incomes.Clear();
        foreach (BudgetItem item in incomes)
        {
            Incomes.Add(item);
        }

        FixedCosts.Clear();
        foreach (BudgetItem item in fixedCosts)
        {
            FixedCosts.Add(item);
        }

        TotalIncome = incomes.Sum(i => i.Amount);
        TotalFixedCosts = fixedCosts.Sum(i => i.Amount);
        DisposableBudget = TotalIncome - TotalFixedCosts;
    }

    [RelayCommand]
    private async Task AddIncome()
    {
        await Shell.Current.GoToAsync($"{nameof(BudgetItemPage)}?isIncome=true");
    }

    [RelayCommand]
    private async Task AddFixedCost()
    {
        await Shell.Current.GoToAsync($"{nameof(BudgetItemPage)}?isIncome=false");
    }

    [RelayCommand]
    private async Task EditItem(BudgetItem item)
    {
        await Shell.Current.GoToAsync($"{nameof(BudgetItemPage)}?isIncome={item.IsIncome}&id={item.Id}");
    }

    [RelayCommand]
    private async Task DeleteItem(BudgetItem item)
    {
        string itemType = item.IsIncome ? "income" : "fixed cost";

        bool confirmed = await Shell.Current.DisplayAlert(
            "Confirm deletion",
            $"Delete {itemType} \"{item.Name}\"?",
            "Delete",
            "Cancel");

        if (!confirmed)
        {
            return;
        }

        await _dataStore.DeleteBudgetItemAsync(item);
        await Load();
    }

    // FR-02: log out deletes the saved login token (Design 3.2)
    [RelayCommand]
    private async Task Logout()
    {
        await _dataStore.LogoutAsync();
        await Shell.Current.GoToAsync("//LoginPage");
    }
}