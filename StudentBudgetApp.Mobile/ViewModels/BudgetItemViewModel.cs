using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Models;
using StudentBudgetApp.Mobile.Services;

namespace StudentBudgetApp.Mobile.ViewModels;

public partial class BudgetItemViewModel : ObservableObject, IQueryAttributable
{
    private readonly IDataStore _dataStore;

    private bool _isIncome;

    // 0 when adding, the id of the item when editing
    private int _itemId;

    public BudgetItemViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    [ObservableProperty]
    private string pageTitle = "";

    [ObservableProperty]
    private string nameLabel = "";

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string amountText = "";

    [ObservableProperty]
    private DateTime startMonth = AppDate.ThisMonth;

    [ObservableProperty]
    private bool isRepeating;

    [ObservableProperty]
    private string nameError = "";

    [ObservableProperty]
    private string amountError = "";

    // Called by Shell when the page is opened with ?isIncome=...&id=...
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _isIncome = bool.Parse(query["isIncome"].ToString()!);

        string itemType = _isIncome ? "income" : "fixed cost";
        PageTitle = "Add " + itemType;
        NameLabel = _isIncome ? "Source *" : "Name *";

        if (!query.ContainsKey("id"))
        {
            return;
        }

        _itemId = int.Parse(query["id"].ToString()!);

        BudgetItem? item = await _dataStore.GetBudgetItemAsync(_isIncome, _itemId);

        if (item == null)
        {
            return;
        }

        PageTitle = "Edit " + itemType;
        Name = item.Name;
        AmountText = item.Amount.ToString("F2", CultureInfo.InvariantCulture);
        StartMonth = item.StartMonth;
        IsRepeating = item.IsRepeating;
    }

    [RelayCommand]
    private async Task Save()
    {
        NameError = "";
        AmountError = "";

        bool isValid = true;

        if (string.IsNullOrWhiteSpace(Name))
        {
            NameError = _isIncome ? "Enter an income source." : "Enter a fixed-cost name.";
            isValid = false;
        }

        if (!BudgetValidator.TryParseAmount(AmountText, out decimal amount))
        {
            AmountError = BudgetValidator.AmountError;
            isValid = false;
        }

        if (!isValid)
        {
            return;
        }

        BudgetItem item = new BudgetItem
        {
            Id = _itemId,
            IsIncome = _isIncome,
            Name = Name.Trim(),
            Amount = amount,
            IsRepeating = IsRepeating,
            StartMonth = new DateTime(StartMonth.Year, StartMonth.Month, 1)
        };

        bool saved;

        if (_itemId == 0)
        {
            saved = await _dataStore.AddBudgetItemAsync(item);
        }
        else
        {
            saved = await _dataStore.UpdateBudgetItemAsync(item);
        }

        if (!saved)
        {
            return;
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task Cancel()
    {
        await Shell.Current.GoToAsync("..");
    }
}