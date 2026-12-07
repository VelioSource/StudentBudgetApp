using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentBudgetApp.Core;
using StudentBudgetApp.Mobile.Services;
using System.Text.RegularExpressions;

namespace StudentBudgetApp.Mobile.ViewModels;

public partial class RegisterViewModel : ObservableObject
{
    private readonly IDataStore _dataStore;

    public RegisterViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string password = "";

    [ObservableProperty]
    private string repeatPassword = "";

    [ObservableProperty]
    private string errorMessage = "";

    [ObservableProperty]
    private bool isBusy;

    [RelayCommand]
    private async Task Register()
    {
        ErrorMessage = "";

        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || !Email.Contains('@'))
        {
            ErrorMessage = "Enter your name and a valid email.";
            return;
        }

        // BR-16: the same rule as the API
        if (!Regex.IsMatch(Password, AccountRules.PasswordPattern))
        {
            ErrorMessage = AccountRules.PasswordError;
            return;
        }

        if (Password != RepeatPassword)
        {
            ErrorMessage = "The passwords are not the same.";
            return;
        }

        IsBusy = true;
        string? error = await _dataStore.RegisterAsync(Name.Trim(), Email.Trim(), Password);

        // US-01: after registering the student can log in, so log in right away
        if (error == null)
        {
            error = await _dataStore.LoginAsync(Email.Trim(), Password);
        }

        IsBusy = false;

        if (error != null)
        {
            ErrorMessage = error;
            return;
        }

        await Shell.Current.GoToAsync("//DashboardPage");
    }

    [RelayCommand]
    private async Task BackToLogin()
    {
        await Shell.Current.GoToAsync("..");
    }
}