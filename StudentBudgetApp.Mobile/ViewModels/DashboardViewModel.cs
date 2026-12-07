using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;
using StudentBudgetApp.Mobile.Services;
using StudentBudgetApp.Mobile.Views;

namespace StudentBudgetApp.Mobile.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IDataStore _dataStore;

    public DashboardViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    [ObservableProperty]
    private string monthTitle = "Dashboard";

    [ObservableProperty]
    private decimal dailyLimit;

    [ObservableProperty]
    private decimal leftToday;

    [ObservableProperty]
    private decimal weeklyLimit;

    [ObservableProperty]
    private decimal remainingMoney;

    [ObservableProperty]
    private decimal monthUsed;

    [ObservableProperty]
    private double monthProgress;

    [ObservableProperty]
    private string monthStatus = "";

    [ObservableProperty]
    private string todayStatus = "";

    [ObservableProperty]
    private Color monthColor = Colors.Green;

    [ObservableProperty]
    private Color todayColor = Colors.Green;

    [ObservableProperty]
    private string message = "";

    [ObservableProperty]
    private bool hasMessage;

    [ObservableProperty]
    private bool hasNoIncome;

    [ObservableProperty]
    private bool isRefreshing;

    public ObservableCollection<CategorySpending> Categories { get; } = new();

    [RelayCommand]
    private async Task Load()
    {
        DashboardData? dashboard = await _dataStore.GetDashboardAsync();

        if (dashboard == null)
        {
            IsRefreshing = false;
            return;
        }

        BudgetResult budget = dashboard.Budget;

        MonthTitle = "Dashboard - " + AppDate.Today.ToString("MMM yyyy", CultureInfo.InvariantCulture);
        DailyLimit = budget.DailyLimit;
        LeftToday = budget.LeftToday;
        WeeklyLimit = budget.WeeklyLimit;
        RemainingMoney = budget.Remaining;
        MonthUsed = budget.MonthUsed;
        MonthProgress = (double)Math.Min(budget.MonthUsed, 1);
        MonthStatus = budget.MonthStatus;
        TodayStatus = budget.TodayStatus;
        MonthColor = GetColor(budget.MonthStatus);
        TodayColor = GetColor(budget.TodayStatus);
        Message = budget.Message;
        HasMessage = budget.Message != "";
        HasNoIncome = budget.Income <= 0;

        Categories.Clear();
        foreach (CategorySpending category in dashboard.Categories)
        {
            Categories.Add(category);
        }

        IsRefreshing = false;
    }
   
    [RelayCommand]
    private async Task AddExpense()
    {
        await Shell.Current.GoToAsync(nameof(AddExpensePage));
    }

    [RelayCommand]
    private async Task AddIncome()
    {
        await Shell.Current.GoToAsync($"{nameof(BudgetItemPage)}?isIncome=true");
    }
    private static Color GetColor(string status)
    {
        if (status == "Over budget")
        {
            return Color.FromArgb("#C62828");
        }

        if (status == "Careful")
        {
            return Color.FromArgb("#EF6C00");
        }

        return Color.FromArgb("#2E7D32");
    }
}