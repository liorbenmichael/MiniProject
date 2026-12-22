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
            _session.SessionChanged += UpdateMenu;
            UpdateMenu();
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            _session.Logout();
            FlyoutIsPresented = false;
            await GoToAsync("//LoginPage");
        }
        private void UpdateMenu()
        {
            bool loggedIn = _session.IsLoggedIn;
//תפריטי הרשמה וחיבור מוצגים רק כשאין משתמש מחובר
            LoginItem.FlyoutItemIsVisible = !loggedIn;
            RegisterItem.FlyoutItemIsVisible = !loggedIn;

            
            UserDetailsItem.FlyoutItemIsVisible = loggedIn;
            Shell.SetFlyoutItemIsVisible(LogoutItem, loggedIn);

            MyItemsItem.FlyoutItemIsVisible = _session.IsDonor;
            DashboardItem.FlyoutItemIsVisible = _session.IsOrganization;
            AdminUsersItem.FlyoutItemIsVisible = _session.IsOrganization;
        }
    }
}
