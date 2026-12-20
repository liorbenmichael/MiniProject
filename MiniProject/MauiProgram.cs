using Microsoft.Extensions.Logging;
using MiniProject.Services;
using MiniProject.Views;
using MiniProject.ViewModels;

namespace MiniProject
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
            builder.Services.AddSingleton<IDatabaseService,DatabaseService>();
            builder.Services.AddSingleton<ISessionService, SessionService>();
            builder.Services.AddSingleton<AppShell>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<UserDetailsViewModel>();
            builder.Services.AddTransient<UserDetailsPage>();
            builder.Services.AddTransient<AdminUsersViewModel>();
            builder.Services.AddTransient<AdminUsersPage>();
            builder.Services.AddTransient<AddItemPage>();
            builder.Services.AddTransient<AddItemViewModel>();
            builder.Services.AddTransient<MyItemsViewModel>();
            builder.Services.AddTransient<MyItemsPage>();
            builder.Services.AddTransient<CatalogViewModel>();
            builder.Services.AddTransient<CatalogPage>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();


            return builder.Build();
        }
    }
}
