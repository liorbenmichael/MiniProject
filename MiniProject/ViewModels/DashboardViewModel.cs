// ViewModel של מסך הדשבורד (לעמותה בלבד).
// טוען ומציג סטטיסטיקות: חפצים שנמסרו, זמן מסירה ממוצע, תורם מוביל וחלוקה לקטגוריות.
using System.Collections.ObjectModel;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        // שירותים שמגיעים מה-DI
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        // מספר החפצים שנמסרו
        private int _deliveredCount;
        public int DeliveredCount
        {
            get => _deliveredCount;
            set { _deliveredCount = value; OnPropertyChanged(); }
        }

        // טקסט זמן המסירה הממוצע
        private string _averageDaysText = string.Empty;
        public string AverageDaysText
        {
            get => _averageDaysText;
            set { _averageDaysText = value; OnPropertyChanged(); }
        }

        // טקסט התורם המוביל
        private string _topDonorText = string.Empty;
        public string TopDonorText
        {
            get => _topDonorText;
            set { _topDonorText = value; OnPropertyChanged(); }
        }

        // כמות החפצים בכל קטגוריה
        public ObservableCollection<NameCount> CategoryCounts { get; } = new();

        // הודעת שגיאה שמוצגת למשתמש
        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        // בנאי: שמירת השירותים והגדרת כותרת
        public DashboardViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "דשבורד";
        }

        // טעינת כל הסטטיסטיקות מה-DB
        public async Task LoadAsync()
        {
            ErrorMessage = string.Empty;

            // בדיקת הרשאה: אם לא עמותה – מנקים את הנתונים ומציגים שגיאה
            if (!_session.IsOrganization)
            {
                DeliveredCount = 0;
                AverageDaysText = string.Empty;
                TopDonorText = string.Empty;
                CategoryCounts.Clear();
                ErrorMessage = "אין לך הרשאה לצפות במסך זה";
                return;
            }

            try
            {
                IsLoading = true;

                // מספר החפצים שנמסרו
                DeliveredCount = await _db.GetDeliveredItemsCountAsync();

                // זמן מסירה ממוצע
                double avgDays = await _db.GetAverageDaysToDeliveryAsync();
                AverageDaysText = DeliveredCount == 0
                    ? "אין עדיין מסירות"
                    : $"{avgDays:0.0} ימים";

                // התורם המוביל
                NameCount? topDonor = await _db.GetTopDonorAsync();
                TopDonorText = topDonor == null
                    ? "אין עדיין חפצים"
                    : $"{topDonor.Name} ({topDonor.Count} חפצים)";

                // חלוקה לפי קטגוריות
                List<NameCount> counts = await _db.GetItemCountByCategoryAsync();
                CategoryCounts.Clear();
                foreach (NameCount nc in counts)
                    CategoryCounts.Add(nc);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}