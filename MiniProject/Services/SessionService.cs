// מימוש שירות ה-Session: שומר את המשתמש המחובר בזיכרון
// ומודיע לשאר האפליקציה (למשל לתפריט) כשמשתמש מתחבר או מתנתק.
using MiniProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProject.Services
{
    public class SessionService: ISessionService
    {
        
        // המשתמש המחובר כרגע – ניתן לשינוי רק מתוך השירות
        public User? CurrentUser { get; private set; }
        // האם יש משתמש מחובר
        public bool IsLoggedIn => CurrentUser != null;
        // בדיקות תפקיד לפי שדה Role של המשתמש
        public bool IsDonor => CurrentUser?.Role == "Donor";
        public bool IsReceiver => CurrentUser?.Role == "Receiver";
        public bool IsOrganization => CurrentUser?.Role == "Organization";

        // שמירת המשתמש כמחובר והודעה על השינוי
        public void Login(User user)
        {
            CurrentUser = user;
            SessionChanged?.Invoke();
        }

        // ניתוק המשתמש והודעה על השינוי
        public void Logout()
        {
            CurrentUser = null;
            SessionChanged?.Invoke();
        }
        // אירוע שמופעל אחרי התחברות או התנתקות
        public event Action? SessionChanged;
    }
}
