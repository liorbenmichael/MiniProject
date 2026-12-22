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
            // רישום שירותים, ViewModels ודפים

            builder.RegisterViewModels();
            builder.RegisterViews();
            builder.RegisterServices();
            return builder.Build();
        }

                    // ===== ViewModels – Transient: מופע חדש בכל כניסה למסך =====

        public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<UserDetailsViewModel>();
            builder.Services.AddTransient<AdminUsersViewModel>();
            builder.Services.AddTransient<AddItemViewModel>();
            builder.Services.AddTransient<MyItemsViewModel>();
            builder.Services.AddTransient<CatalogViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();
            return builder;
        }
        // ===== Views – הדפים + ה-Shell =====

        public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
        {
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<UserDetailsPage>();
            builder.Services.AddTransient<AdminUsersPage>();
            builder.Services.AddTransient<AddItemPage>();
            builder.Services.AddTransient<MyItemsPage>();
            builder.Services.AddTransient<CatalogPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddSingleton<AppShell>();
            return builder;
        }
        // ===== שירותים – Singleton: מופע אחד לכל האפליקציה =====

        public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            builder.Services.AddSingleton<ISessionService, SessionService>();
            return builder;
        }
    }
    
}
