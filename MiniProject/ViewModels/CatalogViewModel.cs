// ViewModel של מסך קטלוג החפצים.
// מציג את החפצים הזמינים עם אפשרות סינון לפי קטגוריה.
using System.Collections.ObjectModel;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class CatalogViewModel : BaseViewModel
    {
        // שירות מסד הנתונים
        private readonly IDatabaseService _db;

        // רשימת הקטגוריות לסינון (כולל "כל הקטגוריות")
        public ObservableCollection<Category> Categories { get; } = new();

        // הקטגוריה שנבחרה – כל שינוי טוען מחדש את החפצים
        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (_selectedCategory == value)
                    return;

                _selectedCategory = value;
                OnPropertyChanged();
                _ = LoadItemsAsync();   
            }
        }

        // החפצים שמוצגים ברשימה
        public ObservableCollection<Item> Items { get; } = new();

        // טקסט עם מספר התוצאות
        private string _resultText = string.Empty;
        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        // בנאי: שמירת השירות והגדרת כותרת
        public CatalogViewModel(IDatabaseService db)
        {
            _db = db;
            Title = "קטלוג חפצים";
        }

        // ===== טעינה – נקראת מ-OnAppearing =====
        public async Task LoadAsync()
        {
            List<Category> list = await _db.GetAllCategoriesAsync();

            // מילוי הקטגוריות, עם אפשרות "כל הקטגוריות" (Id = 0) בראש
            Categories.Clear();
            Categories.Add(new Category { Id = 0, Name = "כל הקטגוריות" });
            foreach (Category c in list)
                Categories.Add(c);

            // בחירת "כל הקטגוריות" – מפעילה את ה-set, ולכן גם את LoadItemsAsync
            SelectedCategory = Categories[0];
        }

        // ===== טעינת החפצים לפי הסינון =====
        private async Task LoadItemsAsync()
        {
            try
            {
                IsLoading = true;

                // שליפה מה-DB: כל החפצים או לפי קטגוריה
                List<Item> items;
                if (SelectedCategory == null || SelectedCategory.Id == 0)
                    items = await _db.GetAvailableItemsAsync();
                else
                    items = await _db.GetAvailableItemsByCategoryAsync(SelectedCategory.Id);

                // מילוי הרשימה והשלמת שם הקטגוריה לתצוגה
                Items.Clear();
                foreach (Item item in items)
                {
                    item.CategoryName = Categories.FirstOrDefault(c => c.Id == item.CategoryId)?.Name ?? "";
                    Items.Add(item);
                }

                // עדכון טקסט מספר התוצאות
                ResultText = items.Count > 0 ? $"נמצאו {items.Count} חפצים" : string.Empty;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}