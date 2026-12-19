using MiniProject.Services;
using MiniProject.Views;
namespace MiniProject
{
    public partial class AppShell : Shell
    {
        private readonly ISessionService _session;

        public AppShell(ISessionService session)
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AddItemPage), typeof(AddItemPage));
            _session = session;
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            _session.Logout();
            FlyoutIsPresented = false;
            await GoToAsync("//LoginPage");
        }
    }
}
