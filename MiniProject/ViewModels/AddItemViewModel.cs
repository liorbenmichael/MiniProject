using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class AddItemViewModel : BaseViewModel
    {
        
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        private string _itemTitle = string.Empty;
        public string ItemTitle
        {
            get => _itemTitle;
            set { _itemTitle = value; OnPropertyChanged(); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        
        public ObservableCollection<Category> Categories { get; } = new();

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); }
        }

        
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        
        public ICommand SaveCommand { get; }

        
        public AddItemViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "העלאת חפץ";
            SaveCommand = new Command(async () => await SaveAsync());
        }

        
        public async Task LoadAsync()
        {
            
            ItemTitle = string.Empty;
            Description = string.Empty;
            ErrorMessage = string.Empty;
            SelectedCategory = null;

            
            List<Category> list = await _db.GetAllCategoriesAsync();

            Categories.Clear();
            foreach (Category c in list)
                Categories.Add(c);
        }

        
        private async Task SaveAsync()
        {
            if (IsLoading)
                return;

            ErrorMessage = string.Empty;

            
            User? user = _session.CurrentUser;
            if (user == null || !_session.IsDonor)
            {
                ErrorMessage = "רק מוסר יכול להעלות חפצים";
                return;
            }

            if (string.IsNullOrWhiteSpace(ItemTitle))
            {
                ErrorMessage = "יש להזין שם לחפץ";
                return;
            }

            if (SelectedCategory == null)
            {
                ErrorMessage = "יש לבחור קטגוריה";
                return;
            }

            try
            {
                IsLoading = true;

                Item newItem = new Item
                {
                    Title = ItemTitle.Trim(),
                    Description = Description.Trim(),
                    CategoryId = SelectedCategory.Id,
                    DonorId = user.Id
                };

                await _db.AddItemAsync(newItem);

                
                await Shell.Current.GoToAsync("..");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}