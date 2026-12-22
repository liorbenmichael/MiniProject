// נקודת ההתחלה של האפליקציה: בניית ה-MauiApp והגדרת פונטים.
// כאן גם נרשמים כל השירותים, ה-ViewModels והדפים ב-Dependency Injection.
using Microsoft.Extensions.Logging;
using MiniProject.Services;
using MiniProject.Views;
using MiniProject.ViewModels;


namespace MiniProject
{
    public static class MauiProgram
    {
        // יוצרת ומגדירה את האפליקציה ומחזירה אותה מוכנה להרצה
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            // הגדרת מחלקת האפליקציה והפונטים
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // לוגים לחלון ה-Debug רק במצב פיתוח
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

        // רושמת את כל ה-ViewModels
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

        // רושמת את כל הדפים; ה-Shell נרשם כ-Singleton כדי שיהיה אחד בלבד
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

        // רושמת את שירות מסד הנתונים ושירות החיבור (Session)
        public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            builder.Services.AddSingleton<ISessionService, SessionService>();
            return builder;
        }
    }
    
}
