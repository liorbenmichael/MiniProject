// ViewModel של מסך "החפצים שלי" (לתורמים).
// מציג את החפצים של התורם ומאפשר להוסיף, לסמן כנמסר ולמחוק.
using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class MyItemsViewModel : BaseViewModel
    {
        // שירותים שמגיעים מה-DI
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        // החפצים של התורם המחובר
        public ObservableCollection<Item> Items { get; } = new();

        // הודעת שגיאה שמוצגת למשתמש
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        // פקודות: מעבר להוספת חפץ, סימון כנמסר ומחיקה
        public ICommand AddItemCommand { get; }
        public ICommand MarkDeliveredCommand { get; }
        public ICommand DeleteCommand { get; }

        // בנאי: שמירת השירותים, הגדרת כותרת ויצירת הפקודות
        public MyItemsViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "החפצים שלי";
            AddItemCommand = new Command(async () => await GoToAddItemAsync());
            MarkDeliveredCommand = new Command<Item>(async item => await MarkDeliveredAsync(item));
            DeleteCommand = new Command<Item>(async item => await DeleteAsync(item));
        }

        // טעינת החפצים של התורם המחובר
        public async Task LoadAsync()
        {
            ErrorMessage = string.Empty;

            // בדיקת הרשאה: רק תורם מחובר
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

                // שליפת הקטגוריות והחפצים מה-DB
                List<Category> categories = await _db.GetAllCategoriesAsync();
                List<Item> items = await _db.GetItemsByDonorAsync(user.Id);

                // מילוי הרשימה והשלמת שם הקטגוריה לתצוגה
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

        // ניווט למסך הוספת חפץ
        private async Task GoToAddItemAsync()
        {
            await Shell.Current.GoToAsync("AddItemPage");
        }

        // סימון חפץ כנמסר ושמירת מועד המסירה
        private async Task MarkDeliveredAsync(Item item)
        {
            // אם כבר נמסר או שיש פעולה בתהליך – לא עושים כלום
            if (item == null || item.Status == "Delivered" || IsLoading)
                return;

            // עדכון הסטטוס ושמירה ב-DB
            item.Status = "Delivered";
            item.DeliveredAt = DateTime.Now;
            await _db.UpdateItemAsync(item);

            // רענון הרשימה
            await LoadAsync();
        }

        // מחיקת חפץ אחרי אישור המשתמש
        private async Task DeleteAsync(Item item)
        {
            if (item == null || IsLoading)
                return;

            // חלון אישור מחיקה
            bool ok = await Shell.Current.DisplayAlertAsync(
                "מחיקת חפץ",
                $"למחוק את \"{item.Title}\"?",
                "מחק",
                "ביטול");

            if (!ok)
                return;

            // מחיקה מה-DB ורענון הרשימה
            await _db.DeleteItemAsync(item);

            await LoadAsync();
        }
    }
}