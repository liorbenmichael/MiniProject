// קוד ה-Shell: רישום נתיבי ניווט, התנתקות,
// ועדכון התפריט לפי מצב החיבור ותפקיד המשתמש.
using MiniProject.Services;
using MiniProject.Views;
namespace MiniProject
{
    public partial class AppShell : Shell
    {
        // שירות ה-Session – יודע מי המשתמש המחובר
        private readonly ISessionService _session;

        // בנאי: רושם נתיב לדף הוספת חפץ, נרשם לשינויי חיבור ומעדכן את התפריט
        public AppShell(ISessionService session)
        {
            InitializeComponent();
            // דף שאינו בתפריט – נרשם כנתיב כדי שאפשר יהיה לנווט אליו
            Routing.RegisterRoute(nameof(AddItemPage), typeof(AddItemPage));
            _session = session;
            // בכל התחברות/התנתקות – לרענן את התפריט
            _session.SessionChanged += UpdateMenu;
            UpdateMenu();
        }

        // לחיצה על "התנתק": ניתוק המשתמש, סגירת התפריט ומעבר לדף ההתחברות
        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            _session.Logout();
            FlyoutIsPresented = false;
            await GoToAsync("//LoginPage");
        }
        // קובעת אילו פריטים יוצגו בתפריט לפי מצב החיבור והתפקיד
        private void UpdateMenu()
        {
            bool loggedIn = _session.IsLoggedIn;
//תפריטי הרשמה וחיבור מוצגים רק כשאין משתמש מחובר
            LoginItem.FlyoutItemIsVisible = !loggedIn;
            RegisterItem.FlyoutItemIsVisible = !loggedIn;

            
            // פרטים אישיים והתנתקות – רק למשתמש מחובר
            UserDetailsItem.FlyoutItemIsVisible = loggedIn;
            Shell.SetFlyoutItemIsVisible(LogoutItem, loggedIn);

            // פריטים לפי תפקיד: "החפצים שלי" לתורם, דשבורד וניהול לעמותה
            MyItemsItem.FlyoutItemIsVisible = _session.IsDonor;
            DashboardItem.FlyoutItemIsVisible = _session.IsOrganization;
            AdminUsersItem.FlyoutItemIsVisible = _session.IsOrganization;
        }
    }
}
