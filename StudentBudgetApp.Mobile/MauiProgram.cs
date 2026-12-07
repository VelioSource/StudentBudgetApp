using Microsoft.Extensions.Logging;
using StudentBudgetApp.Mobile.Services;
using StudentBudgetApp.Mobile.ViewModels;
using StudentBudgetApp.Mobile.Views;

namespace StudentBudgetApp.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            //Singleton means only one is created, so every screen sees the same data. When an expense is added on one page and the dashboard sees it.
            builder.Services.AddSingleton<IDataStore, ApiDataStore>();

            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();

            builder.Services.AddTransient<ExpensesViewModel>();
            builder.Services.AddTransient<AddExpenseViewModel>();
            builder.Services.AddTransient<ExpensesPage>();
            builder.Services.AddTransient<AddExpensePage>();

            builder.Services.AddTransient<BudgetViewModel>();
            builder.Services.AddTransient<BudgetItemViewModel>();
            builder.Services.AddTransient<BudgetPage>();
            builder.Services.AddTransient<BudgetItemPage>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();

            return builder.Build();
        }
    }
}
