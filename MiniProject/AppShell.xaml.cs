using MiniProject.Services;
namespace MiniProject
{
    public partial class AppShell : Shell
    {
        private readonly ISessionService _session;

        public AppShell(ISessionService session)
        {
            InitializeComponent();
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
