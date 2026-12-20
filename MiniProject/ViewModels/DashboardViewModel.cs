using System.Collections.ObjectModel;
using MiniProject.Models;
using MiniProject.Services;

namespace MiniProject.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly IDatabaseService _db;
        private readonly ISessionService _session;

        private int _deliveredCount;
        public int DeliveredCount
        {
            get => _deliveredCount;
            set { _deliveredCount = value; OnPropertyChanged(); }
        }

        private string _averageDaysText = string.Empty;
        public string AverageDaysText
        {
            get => _averageDaysText;
            set { _averageDaysText = value; OnPropertyChanged(); }
        }

        private string _topDonorText = string.Empty;
        public string TopDonorText
        {
            get => _topDonorText;
            set { _topDonorText = value; OnPropertyChanged(); }
        }

        public ObservableCollection<NameCount> CategoryCounts { get; } = new();

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public DashboardViewModel(IDatabaseService db, ISessionService session)
        {
            _db = db;
            _session = session;
            Title = "דשבורד";
        }

        public async Task LoadAsync()
        {
            ErrorMessage = string.Empty;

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

                DeliveredCount = await _db.GetDeliveredItemsCountAsync();

                double avgDays = await _db.GetAverageDaysToDeliveryAsync();
                AverageDaysText = DeliveredCount == 0
                    ? "אין עדיין מסירות"
                    : $"{avgDays:0.0} ימים";

                NameCount? topDonor = await _db.GetTopDonorAsync();
                TopDonorText = topDonor == null
                    ? "אין עדיין חפצים"
                    : $"{topDonor.Name} ({topDonor.Count} חפצים)";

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