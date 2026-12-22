// ViewModel של מסך ההתחברות.
// בודק שם משתמש וסיסמה מול ה-DB, ושומר את המשתמש ב-Session.
using MiniProject.Models;
using MiniProject.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MiniProject.ViewModels
{
    public class LoginViewModel: BaseViewModel
    {
        // שירותים שמגיעים מה-DI
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;
        // שם המשתמש שהוקלד
        private string _userName = string.Empty;
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }
        // הסיסמה שהוקלדה
        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }
        // הודעת שגיאה שמוצגת למשתמש
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }
        // פקודת כפתור ההתחברות
        public ICommand LoginCommand { get; }
        // בנאי: שמירת השירותים, הגדרת כותרת ויצירת הפקודה
        public LoginViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "התחברות";
            LoginCommand = new Command(async () => await LoginAsync());
        }
        // תהליך ההתחברות
        private async Task LoginAsync()
        {
            
            // מניעת לחיצה כפולה
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;

            
            // ולידציה: שני השדות חובה
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "יש למלא שם משתמש וסיסמה";
                return;
            }

            try
            {
                IsLoading = true;

                
                // חיפוש המשתמש ב-DB
                User? user = await _db.GetUserByUserNameAsync(UserName.Trim());

                
                // בדיקה שהמשתמש קיים והסיסמה נכונה
                if (user == null || user.Password != Password)
                {
                    ErrorMessage = "שם משתמש או סיסמה שגויים";
                    return;
                }

                
                // בדיקה שהמשתמש לא חסום
                if (user.IsBlocked)
                {
                    ErrorMessage = "החשבון שלך חסום. פנה לעמותה";
                    return;
                }

                
                // שמירת המשתמש כמחובר
                _session.Login(user);

                
                // ניקוי השדות
                UserName = string.Empty;
                Password = string.Empty;

                
                // מעבר לדף הבית
                await Shell.Current.GoToAsync("//HomePage");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
