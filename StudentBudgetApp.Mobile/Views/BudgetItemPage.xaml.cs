using StudentBudgetApp.Mobile.ViewModels;

namespace StudentBudgetApp.Mobile.Views;

public partial class BudgetItemPage : ContentPage
{
    public BudgetItemPage(BudgetItemViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}