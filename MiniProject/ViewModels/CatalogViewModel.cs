using System.Collections.ObjectModel;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class CatalogViewModel : BaseViewModel
    {
        private readonly IDatabaseService _db;

        public ObservableCollection<Category> Categories { get; } = new();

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

        public ObservableCollection<Item> Items { get; } = new();

        private string _resultText = string.Empty;
        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        public CatalogViewModel(IDatabaseService db)
        {
            _db = db;
            Title = "קטלוג חפצים";
        }

        // ===== טעינה – נקראת מ-OnAppearing =====
        public async Task LoadAsync()
        {
            List<Category> list = await _db.GetAllCategoriesAsync();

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

                List<Item> items;
                if (SelectedCategory == null || SelectedCategory.Id == 0)
                    items = await _db.GetAvailableItemsAsync();
                else
                    items = await _db.GetAvailableItemsByCategoryAsync(SelectedCategory.Id);

                Items.Clear();
                foreach (Item item in items)
                {
                    item.CategoryName = Categories.FirstOrDefault(c => c.Id == item.CategoryId)?.Name ?? "";
                    Items.Add(item);
                }

                ResultText = items.Count > 0 ? $"נמצאו {items.Count} חפצים" : string.Empty;
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}