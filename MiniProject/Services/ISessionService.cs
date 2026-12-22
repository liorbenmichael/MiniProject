// ממשק שירות ה-Session: שומר מי המשתמש המחובר כרגע ומה התפקיד שלו.
using MiniProject.Models;

namespace MiniProject.Services
{
    public interface ISessionService
    {
        // המשתמש המחובר (null אם אין)
        User? CurrentUser { get; }
        // האם יש משתמש מחובר
        bool IsLoggedIn { get; }
        // בדיקות תפקיד של המשתמש המחובר
        bool IsDonor { get; }
        bool IsReceiver { get; }
        bool IsOrganization { get; }

        // התחברות והתנתקות
        void Login(User user);
        void Logout();
        // אירוע שמופעל בכל שינוי במצב החיבור
        event Action? SessionChanged;
    }
}