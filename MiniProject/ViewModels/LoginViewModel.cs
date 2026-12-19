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
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;
        private string _userName = string.Empty;
        public string UserName
        {
            get => _userName;
            set { _userName = value; OnPropertyChanged(); }
        }
        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }
        public ICommand LoginCommand { get; }
        public LoginViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "התחברות";
            LoginCommand = new Command(async () => await LoginAsync());
        }
        private async Task LoginAsync()
        {
            
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;

            
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "יש למלא שם משתמש וסיסמה";
                return;
            }

            try
            {
                IsLoading = true;

                
                User? user = await _db.GetUserByUserNameAsync(UserName.Trim());

                
                if (user == null || user.Password != Password)
                {
                    ErrorMessage = "שם משתמש או סיסמה שגויים";
                    return;
                }

                
                if (user.IsBlocked)
                {
                    ErrorMessage = "החשבון שלך חסום. פנה לעמותה";
                    return;
                }

                
                _session.Login(user);

                
                UserName = string.Empty;
                Password = string.Empty;

                
                await Shell.Current.GoToAsync("//HomePage");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
