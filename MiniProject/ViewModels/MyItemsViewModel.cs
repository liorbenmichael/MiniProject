using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class MyItemsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        public ObservableCollection<Item> Items { get; } = new();

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public ICommand AddItemCommand { get; }
        public ICommand MarkDeliveredCommand { get; }
        public ICommand DeleteCommand { get; }

        public MyItemsViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "החפצים שלי";
            AddItemCommand = new Command(async () => await GoToAddItemAsync());
            MarkDeliveredCommand = new Command<Item>(async item => await MarkDeliveredAsync(item));
            DeleteCommand = new Command<Item>(async item => await DeleteAsync(item));
        }

        public async Task LoadAsync()
        {
            ErrorMessage = string.Empty;

            User? user = _session.CurrentUser;
            if (user == null || !_session.IsDonor)
            {
                Items.Clear();
                ErrorMessage = "מסך זה מיועד למוסרים בלבד";
                return;
            }

            try
            {
                IsLoading = true;

                List<Category> categories = await _db.GetAllCategoriesAsync();
                List<Item> items = await _db.GetItemsByDonorAsync(user.Id);

                Items.Clear();
                foreach (Item item in items)
                {
                    item.CategoryName = categories.FirstOrDefault(c => c.Id == item.CategoryId)?.Name ?? "";
                    Items.Add(item);
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task GoToAddItemAsync()
        {
            await Shell.Current.GoToAsync("AddItemPage");
        }

        private async Task MarkDeliveredAsync(Item item)
        {
            if (item == null || item.Status == "Delivered" || IsLoading)
                return;

            item.Status = "Delivered";
            item.DeliveredAt = DateTime.Now;
            await _db.UpdateItemAsync(item);

            await LoadAsync();
        }

        private async Task DeleteAsync(Item item)
        {
            if (item == null || IsLoading)
                return;

            bool ok = await Shell.Current.DisplayAlertAsync(
                "מחיקת חפץ",
                $"למחוק את \"{item.Title}\"?",
                "מחק",
                "ביטול");

            if (!ok)
                return;

            await _db.DeleteItemAsync(item);

            await LoadAsync();
        }
    }
}