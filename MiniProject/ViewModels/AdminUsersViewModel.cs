// ViewModel של מסך ניהול המשתמשים (לעמותה בלבד).
// מאפשר לצפות בכל המשתמשים, לחסום/לשחרר ולשנות תפקיד.
using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class AdminUsersViewModel : BaseViewModel
    {
        
        // שירותים שמגיעים מה-DI
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        
        // רשימת המשתמשים שמוצגת במסך
        public ObservableCollection<User> Users { get; } = new();

        
        // הודעת שגיאה שמוצגת למשתמש
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

       
        // פקודות לכפתורים בכל שורה: חסימה/שחרור ושינוי תפקיד
        public ICommand ToggleBlockCommand { get; }
        public ICommand ChangeRoleCommand { get; }

        
        // בנאי: שמירת השירותים, הגדרת כותרת ויצירת הפקודות
        public AdminUsersViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "ניהול משתמשים";
            ToggleBlockCommand = new Command<User>(async user => await ToggleBlockAsync(user));
            ChangeRoleCommand = new Command<User>(async user => await ChangeRoleAsync(user));
        }

        
        // טעינת רשימת המשתמשים (רק אם המשתמש המחובר הוא עמותה)
        public async Task LoadAsync()
        {
            ErrorMessage = string.Empty;

            // בדיקת הרשאה
            if (!_session.IsOrganization)
            {
                Users.Clear();
                ErrorMessage = "אין לך הרשאה לצפות במסך זה";
                return;
            }

            try
            {
                IsLoading = true;

                // שליפה מה-DB ומילוי הרשימה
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

        
        // חסימה או שחרור של משתמש
        private async Task ToggleBlockAsync(User user)
        {
            if (user == null || IsLoading)
                return;

            ErrorMessage = string.Empty;

            // אסור לחסום את עצמך
            if (user.Id == _session.CurrentUser?.Id)
            {
                ErrorMessage = "לא ניתן לחסום את החשבון שלך";
                return;
            }

            // היפוך מצב החסימה ושמירה ב-DB
            user.IsBlocked = !user.IsBlocked;
            await _db.UpdateUserAsync(user);

            // רענון הרשימה
            await LoadAsync();
        }

        
        // שינוי תפקיד של משתמש דרך חלון בחירה
        private async Task ChangeRoleAsync(User user)
        {
            if (user == null || IsLoading)
                return;

            ErrorMessage = string.Empty;

            // אסור לשנות את התפקיד של עצמך
            if (user.Id == _session.CurrentUser?.Id)
            {
                ErrorMessage = "לא ניתן לשנות את התפקיד שלך";
                return;
            }

            // הצגת חלון בחירת תפקיד
            string? choice = await Shell.Current.DisplayActionSheetAsync(
                $"תפקיד חדש עבור {user.UserName}",
                "ביטול",
                null,
                "מוסר", "מקבל", "עמותה");

            // המרת הבחירה בעברית לערך שנשמר ב-DB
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

            // ביטול או אותו תפקיד – לא עושים כלום
            if (newRole == null || newRole == user.Role)
                return;

            // שמירת התפקיד החדש ורענון הרשימה
            user.Role = newRole;
            await _db.UpdateUserAsync(user);

            await LoadAsync();
        }
    }
}