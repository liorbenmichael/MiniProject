// ViewModel של מסך ההרשמה.
// בודק את תקינות הקלט, מוודא שאין כפילות ב-DB ויוצר משתמש חדש.
    using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using MiniProject.Services;
using MiniProject.Models;   

namespace MiniProject.ViewModels
{
    public class RegisterViewModel: BaseViewModel
    {
        // שירות מסד הנתונים
        private readonly IDatabaseService _db;
        // שם המשתמש שהוקלד
        private string _userName = string.Empty;
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }

        // כתובת המייל שהוקלדה
        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        // הסיסמה
        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        // אימות הסיסמה
        private string _confirmPassword = string.Empty;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { _confirmPassword = value; OnPropertyChanged(); }
        }

        // אינדקס התפקיד שנבחר ב-Picker (0 = מוסר, 1 = מקבל, -1 = לא נבחר)
        private int _selectedRoleIndex = -1;
        public int SelectedRoleIndex
        {
            get => _selectedRoleIndex;
            set { _selectedRoleIndex = value; OnPropertyChanged(); }
        }

        // הודעת שגיאה שמוצגת למשתמש
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }
        // פקודת כפתור ההרשמה
        public ICommand RegisterCommand { get; }
        // בנאי: שמירת השירות, הגדרת כותרת ויצירת הפקודה
        public RegisterViewModel(IDatabaseService db)
        {
            _db = db;
            Title = "הרשמה";
            RegisterCommand = new Command(async () => await RegisterAsync());
        }
        // תהליך ההרשמה
        private async Task RegisterAsync()
        {
            // מניעת לחיצה כפולה
            if (IsLoading)
                return;
            ErrorMessage = string.Empty;
            // ולידציה: כל השדות חובה
            if (string.IsNullOrWhiteSpace(UserName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ErrorMessage = "יש למלא את כל השדות";
                return;
            }
            string userName = UserName.Trim();
            string email = Email.Trim();

            // ולידציה: אורך שם המשתמש
            if (userName.Length < 3 || userName.Length > 30)
            {
                ErrorMessage = "שם המשתמש חייב להכיל 3 עד 30 תווים";
                return;
            }

            // ולידציה: פורמט מייל בסיסי
            if (!email.Contains("@") || !email.Contains("."))
            {
                ErrorMessage = "כתובת המייל אינה תקינה";
                return;
            }

            // ולידציה: אורך סיסמה מינימלי
            if (Password.Length < 6)
            {
                ErrorMessage = "הסיסמה חייבת להכיל לפחות 6 תווים";
                return;
            }

            // ולידציה: התאמה בין הסיסמה לאימות
            if (Password != ConfirmPassword)
            {
                ErrorMessage = "הסיסמאות אינן תואמות";
                return;
            }

            // ולידציה: חובה לבחור תפקיד
            if (SelectedRoleIndex == -1)
            {
                ErrorMessage = "יש לבחור תפקיד";
                return;
            }
            try
            {
                IsLoading = true;
                // בדיקה מול ה-DB: שם משתמש ומייל לא תפוסים
                if (await _db.IsUserNameTakenAsync(userName))
                {
                    ErrorMessage = "שם המשתמש תפוס";
                    return;
                }
                if (await _db.IsEmailTakenAsync(email))
                {
                    ErrorMessage = "המייל כבר רשום במערכת";
                    return;
                }
                // יצירת המשתמש ושמירתו ב-DB
                User newUser = new User
                {
                    UserName = userName,
                    Email = email,
                    Password = Password,
                    Role = SelectedRoleIndex == 0 ? "Donor" : "Receiver"
                };
                await _db.AddUserAsync(newUser);
                // ניקוי הטופס
                UserName = string.Empty;
                Email = string.Empty;
                Password = string.Empty;
                ConfirmPassword = string.Empty;
                SelectedRoleIndex = -1;
                // הודעת הצלחה ומעבר לדף ההתחברות
                await Shell.Current.DisplayAlertAsync("הרשמה הצליחה", "אפשר להתחבר עכשיו", "אישור");
                await Shell.Current.GoToAsync("//LoginPage");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
