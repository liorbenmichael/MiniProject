// ViewModel של מסך "הפרטים שלי".
// מציג את פרטי המשתמש המחובר ומאפשר לעדכן מייל ולשנות סיסמה.
using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class UserDetailsViewModel : BaseViewModel
    {
        
        // שירותים שמגיעים מה-DI
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        
        // שם המשתמש (לתצוגה בלבד)
        private string _userName = string.Empty;
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }

        // תפקיד המשתמש (לתצוגה בלבד)
        private string _role = string.Empty;
        public string Role
        {
            get => _role;
            set { _role = value; OnPropertyChanged(); }
        }

        
        // המייל – ניתן לעריכה
        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        
        // שדות שינוי סיסמה: נוכחית, חדשה ואימות
        private string _currentPassword = string.Empty;
        public string CurrentPassword
        {
            get => _currentPassword;
            set { _currentPassword = value; OnPropertyChanged(); }
        }

        private string _newPassword = string.Empty;
        public string NewPassword
        {
            get => _newPassword;
            set { _newPassword = value; OnPropertyChanged(); }
        }

        private string _confirmNewPassword = string.Empty;
        public string ConfirmNewPassword
        {
            get => _confirmNewPassword;
            set { _confirmNewPassword = value; OnPropertyChanged(); }
        }

        
        // הודעת שגיאה
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        // הודעת הצלחה
        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set { _successMessage = value; OnPropertyChanged(); }
        }

        
        // פקודות: שמירת מייל ושינוי סיסמה
        public ICommand SaveEmailCommand { get; }
        public ICommand ChangePasswordCommand { get; }

        
        // בנאי: שמירת השירותים, הגדרת כותרת ויצירת הפקודות
        public UserDetailsViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "הפרטים שלי";
            SaveEmailCommand = new Command(async () => await SaveEmailAsync());
            ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
        }

        
        // טעינת פרטי המשתמש המחובר לשדות המסך
        public void LoadUser()
        {
            // איפוס הודעות ושדות סיסמה
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmNewPassword = string.Empty;

            // אם אין משתמש מחובר – מנקים ומציגים שגיאה
            User? user = _session.CurrentUser;
            if (user == null)
            {
                UserName = string.Empty;
                Role = string.Empty;
                Email = string.Empty;
                ErrorMessage = "יש להתחבר כדי לראות את הפרטים";
                return;
            }

            // מילוי הפרטים מהמשתמש המחובר
            UserName = user.UserName;
            Role = user.Role;
            Email = user.Email;
        }

        
        // עדכון כתובת המייל
        private async Task SaveEmailAsync()
        {
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            // בדיקה שיש משתמש מחובר
            User? user = _session.CurrentUser;
            if (user == null)
            {
                ErrorMessage = "יש להתחבר כדי לעדכן פרטים";
                return;
            }

            
            // ולידציה: מייל חובה
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "יש להזין מייל";
                return;
            }

            string email = Email.Trim();

            // ולידציה: פורמט מייל בסיסי
            if (!email.Contains("@") || !email.Contains("."))
            {
                ErrorMessage = "כתובת המייל אינה תקינה";
                return;
            }

            // ולידציה: המייל שונה מהקיים
            if (email == user.Email)
            {
                ErrorMessage = "זה כבר המייל שלך";
                return;
            }

            try
            {
                IsLoading = true;

                // בדיקה מול ה-DB שהמייל לא תפוס
                if (await _db.IsEmailTakenAsync(email))
                {
                    ErrorMessage = "המייל כבר רשום במערכת";
                    return;
                }

                // שמירה ב-DB
                user.Email = email;
                await _db.UpdateUserAsync(user);

                Email = email;
                SuccessMessage = "המייל עודכן בהצלחה";
            }
            finally
            {
                IsLoading = false;
            }
        }

        
        // שינוי סיסמה
        private async Task ChangePasswordAsync()
        {
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            // בדיקה שיש משתמש מחובר
            User? user = _session.CurrentUser;
            if (user == null)
            {
                ErrorMessage = "יש להתחבר כדי לשנות סיסמה";
                return;
            }

            
            // ולידציה: כל שדות הסיסמה חובה
            if (string.IsNullOrWhiteSpace(CurrentPassword) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(ConfirmNewPassword))
            {
                ErrorMessage = "יש למלא את כל שדות הסיסמה";
                return;
            }

            // בדיקה שהסיסמה הנוכחית נכונה
            if (CurrentPassword != user.Password)
            {
                ErrorMessage = "הסיסמה הנוכחית שגויה";
                return;
            }

            // ולידציה: אורך הסיסמה החדשה
            if (NewPassword.Length < 6)
            {
                ErrorMessage = "הסיסמה החדשה חייבת להכיל לפחות 6 תווים";
                return;
            }

            // ולידציה: התאמה לאימות
            if (NewPassword != ConfirmNewPassword)
            {
                ErrorMessage = "הסיסמאות החדשות אינן תואמות";
                return;
            }

            // ולידציה: הסיסמה החדשה שונה מהנוכחית
            if (NewPassword == CurrentPassword)
            {
                ErrorMessage = "הסיסמה החדשה זהה לנוכחית";
                return;
            }

            try
            {
                IsLoading = true;

                // שמירת הסיסמה החדשה ב-DB
                user.Password = NewPassword;
                await _db.UpdateUserAsync(user);

                // ניקוי השדות והודעת הצלחה
                CurrentPassword = string.Empty;
                NewPassword = string.Empty;
                ConfirmNewPassword = string.Empty;
                SuccessMessage = "הסיסמה שונתה בהצלחה";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}