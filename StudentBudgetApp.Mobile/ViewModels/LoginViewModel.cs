using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentBudgetApp.Mobile.Services;
using StudentBudgetApp.Mobile.Views;

namespace StudentBudgetApp.Mobile.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IDataStore _dataStore;

    public LoginViewModel(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    [ObservableProperty]
    private string email = "";

    [ObservableProperty]
    private string password = "";

    [ObservableProperty]
    private string errorMessage = "";

    [ObservableProperty]
    private bool isBusy;

    // Design 4.2: with a saved login the app opens the Dashboard directly
    [RelayCommand]
    private async Task CheckLoggedIn()
    {
        if (await _dataStore.IsLoggedInAsync())
        {
            await Shell.Current.GoToAsync("//DashboardPage");
        }
    }

    [RelayCommand]
    private async Task Login()
    {
        ErrorMessage = "";

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Enter your email and password.";
            return;
        }

        IsBusy = true;
        string? error = await _dataStore.LoginAsync(Email.Trim(), Password);
        IsBusy = false;

        if (error != null)
        {
            ErrorMessage = error;
            return;
        }

        Password = "";
        await Shell.Current.GoToAsync("//DashboardPage");
    }

    [RelayCommand]
    private async Task GoToRegister()
    {
        await Shell.Current.GoToAsync(nameof(RegisterPage));
    }
}