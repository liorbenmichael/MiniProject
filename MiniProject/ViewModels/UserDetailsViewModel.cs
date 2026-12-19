using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class UserDetailsViewModel : BaseViewModel
    {
        
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        
        private string _userName = string.Empty;
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }

        private string _role = string.Empty;
        public string Role
        {
            get => _role;
            set { _role = value; OnPropertyChanged(); }
        }

        
        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        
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

        
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        private string _successMessage = string.Empty;
        public string SuccessMessage
        {
            get => _successMessage;
            set { _successMessage = value; OnPropertyChanged(); }
        }

        
        public ICommand SaveEmailCommand { get; }
        public ICommand ChangePasswordCommand { get; }

        
        public UserDetailsViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "הפרטים שלי";
            SaveEmailCommand = new Command(async () => await SaveEmailAsync());
            ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
        }

        
        public void LoadUser()
        {
            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmNewPassword = string.Empty;

            User? user = _session.CurrentUser;
            if (user == null)
            {
                UserName = string.Empty;
                Role = string.Empty;
                Email = string.Empty;
                ErrorMessage = "יש להתחבר כדי לראות את הפרטים";
                return;
            }

            UserName = user.UserName;
            Role = user.Role;
            Email = user.Email;
        }

        
        private async Task SaveEmailAsync()
        {
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            User? user = _session.CurrentUser;
            if (user == null)
            {
                ErrorMessage = "יש להתחבר כדי לעדכן פרטים";
                return;
            }

            
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "יש להזין מייל";
                return;
            }

            string email = Email.Trim();

            if (!email.Contains("@") || !email.Contains("."))
            {
                ErrorMessage = "כתובת המייל אינה תקינה";
                return;
            }

            if (email == user.Email)
            {
                ErrorMessage = "זה כבר המייל שלך";
                return;
            }

            try
            {
                IsLoading = true;

                if (await _db.IsEmailTakenAsync(email))
                {
                    ErrorMessage = "המייל כבר רשום במערכת";
                    return;
                }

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

        
        private async Task ChangePasswordAsync()
        {
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;
            SuccessMessage = string.Empty;

            User? user = _session.CurrentUser;
            if (user == null)
            {
                ErrorMessage = "יש להתחבר כדי לשנות סיסמה";
                return;
            }

            
            if (string.IsNullOrWhiteSpace(CurrentPassword) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(ConfirmNewPassword))
            {
                ErrorMessage = "יש למלא את כל שדות הסיסמה";
                return;
            }

            if (CurrentPassword != user.Password)
            {
                ErrorMessage = "הסיסמה הנוכחית שגויה";
                return;
            }

            if (NewPassword.Length < 6)
            {
                ErrorMessage = "הסיסמה החדשה חייבת להכיל לפחות 6 תווים";
                return;
            }

            if (NewPassword != ConfirmNewPassword)
            {
                ErrorMessage = "הסיסמאות החדשות אינן תואמות";
                return;
            }

            if (NewPassword == CurrentPassword)
            {
                ErrorMessage = "הסיסמה החדשה זהה לנוכחית";
                return;
            }

            try
            {
                IsLoading = true;

                user.Password = NewPassword;
                await _db.UpdateUserAsync(user);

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