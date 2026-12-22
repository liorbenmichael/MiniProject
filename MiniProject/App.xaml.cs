// מחלקת האפליקציה הראשית.
// מקבלת את ה-AppShell דרך DI ופותחת איתו את החלון הראשי.
using Microsoft.Extensions.DependencyInjection;

namespace MiniProject
{
    public partial class App : Application
    {
        // ה-Shell שמוצג בחלון (מגיע מה-DI)
        private readonly AppShell _shell;

        // בנאי: טוען את משאבי ה-XAML ושומר את ה-Shell
        public App(AppShell shell)
        {
            InitializeComponent();
            _shell = shell;
        }

        // יוצר את החלון הראשי של האפליקציה עם ה-Shell כתוכן
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(_shell);
        }
    }
}