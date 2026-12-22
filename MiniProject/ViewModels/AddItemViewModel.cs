// ViewModel של מסך העלאת חפץ חדש.
// מטפל בטעינת הקטגוריות, בבדיקת הקלט ובשמירת החפץ ב-DB.
using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class AddItemViewModel : BaseViewModel
    {
        
        // שירותים שמגיעים מה-DI
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        // שם החפץ שהמשתמש מקליד
        private string _itemTitle = string.Empty;
        public string ItemTitle
        {
            get => _itemTitle;
            set { _itemTitle = value; OnPropertyChanged(); }
        }

        // תיאור החפץ
        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        
        // רשימת הקטגוריות לבחירה ב-Picker
        public ObservableCollection<Category> Categories { get; } = new();

        // הקטגוריה שנבחרה
        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); }
        }

        
        // הודעת שגיאה שמוצגת למשתמש
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        
        // פקודת כפתור השמירה
        public ICommand SaveCommand { get; }

        
        // בנאי: שמירת השירותים, הגדרת כותרת ויצירת הפקודה
        public AddItemViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "העלאת חפץ";
            SaveCommand = new Command(async () => await SaveAsync());
        }

        
        // נקראת בכל כניסה למסך: איפוס הטופס וטעינת הקטגוריות
        public async Task LoadAsync()
        {
            
            // איפוס שדות הטופס
            ItemTitle = string.Empty;
            Description = string.Empty;
            ErrorMessage = string.Empty;
            SelectedCategory = null;

            
            // טעינת הקטגוריות מה-DB
            List<Category> list = await _db.GetAllCategoriesAsync();

            Categories.Clear();
            foreach (Category c in list)
                Categories.Add(c);
        }

        
        // שמירת החפץ החדש
        private async Task SaveAsync()
        {
            // מניעת לחיצה כפולה בזמן שמירה
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;

            
            // בדיקת הרשאה: רק תורם מחובר יכול להעלות חפץ
            User? user = _session.CurrentUser;
            if (user == null || !_session.IsDonor)
            {
                ErrorMessage = "רק מוסר יכול להעלות חפצים";
                return;
            }

            // ולידציה: שם חפץ חובה
            if (string.IsNullOrWhiteSpace(ItemTitle))
            {
                ErrorMessage = "יש להזין שם לחפץ";
                return;
            }

            // ולידציה: חובה לבחור קטגוריה
            if (SelectedCategory == null)
            {
                ErrorMessage = "יש לבחור קטגוריה";
                return;
            }

            try
            {
                IsLoading = true;

                // יצירת החפץ ושמירתו ב-DB
                Item newItem = new Item
                {
                    Title = ItemTitle.Trim(),
                    Description = Description.Trim(),
                    CategoryId = SelectedCategory.Id,
                    DonorId = user.Id
                };

                await _db.AddItemAsync(newItem);

                
                // חזרה למסך הקודם
                await Shell.Current.GoToAsync("..");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}