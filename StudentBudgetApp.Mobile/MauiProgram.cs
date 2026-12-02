using Microsoft.Extensions.Logging;
using StudentBudgetApp.Mobile.Services;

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
            builder.Services.AddSingleton<IDataStore, MockDataStore>();
            return builder.Build();
        }
    }
}
