using StudentBudgetApp.Mobile.ViewModels;

namespace StudentBudgetApp.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Wait until the app has finished starting, then check the login
        Dispatcher.Dispatch(async () => await _viewModel.CheckLoggedInCommand.ExecuteAsync(null));
    }
}