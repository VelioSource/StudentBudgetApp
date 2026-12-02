using StudentBudgetApp.Mobile.ViewModels;

namespace StudentBudgetApp.Mobile.Views;

public partial class AddExpensePage : ContentPage
{
    public AddExpensePage(AddExpenseViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}