using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class AdminUsersViewModel : BaseViewModel
    {
        
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        
        public ObservableCollection<User> Users { get; } = new();

        
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

       
        public ICommand ToggleBlockCommand { get; }
        public ICommand ChangeRoleCommand { get; }

        
        public AdminUsersViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "ניהול משתמשים";
            ToggleBlockCommand = new Command<User>(async user => await ToggleBlockAsync(user));
            ChangeRoleCommand = new Command<User>(async user => await ChangeRoleAsync(user));
        }

        
        public async Task LoadAsync()
        {
            ErrorMessage = string.Empty;

            if (!_session.IsOrganization)
            {
                Users.Clear();
                ErrorMessage = "אין לך הרשאה לצפות במסך זה";
                return;
            }

            try
            {
                IsLoading = true;

                List<User> list = await _db.GetAllUsersAsync();

                Users.Clear();
                foreach (User u in list)
                    Users.Add(u);
            }
            finally
            {
                IsLoading = false;
            }
        }

        
        private async Task ToggleBlockAsync(User user)
        {
            if (user == null || IsLoading)
                return;

            ErrorMessage = string.Empty;

            if (user.Id == _session.CurrentUser?.Id)
            {
                ErrorMessage = "לא ניתן לחסום את החשבון שלך";
                return;
            }

            user.IsBlocked = !user.IsBlocked;
            await _db.UpdateUserAsync(user);

            await LoadAsync();
        }

        
        private async Task ChangeRoleAsync(User user)
        {
            if (user == null || IsLoading)
                return;

            ErrorMessage = string.Empty;

            if (user.Id == _session.CurrentUser?.Id)
            {
                ErrorMessage = "לא ניתן לשנות את התפקיד שלך";
                return;
            }

            string? choice = await Shell.Current.DisplayActionSheetAsync(
                $"תפקיד חדש עבור {user.UserName}",
                "ביטול",
                null,
                "מוסר", "מקבל", "עמותה");

            string? newRole;
            switch (choice)
            {
                case "מוסר":
                    newRole = "Donor";
                    break;
                case "מקבל":
                    newRole = "Receiver";
                    break;
                case "עמותה":
                    newRole = "Organization";
                    break;
                default:
                    newRole = null;   
                    break;
            }

            if (newRole == null || newRole == user.Role)
                return;

            user.Role = newRole;
            await _db.UpdateUserAsync(user);

            await LoadAsync();
        }
    }
}