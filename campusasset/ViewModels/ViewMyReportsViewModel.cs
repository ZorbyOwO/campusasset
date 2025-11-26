using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using campusasset.Models;
using System.Collections.ObjectModel;

namespace campusasset.ViewModels
{
    public partial class ViewMyReportsViewModel : BaseViewModel
    {
        [ObservableProperty]
        private ObservableCollection<Report> reports = new();

        [ObservableProperty]
        private int pendingCount;

        [ObservableProperty]
        private int inProgressCount;

        [ObservableProperty]
        private int completedCount;

        public ViewMyReportsViewModel()
        {
            Title = "My Reports";
            LoadReports();
        }

        private void LoadReports()
        {
            // TODO: Load from actual data source
            // Mock data for now
            Reports = new ObservableCollection<Report>
            {
                new Report
                {
                    AssetName = "Chair",
                    AssetType = "Furniture",
                    Description = "Chair broken, not safe to use and may too shaky",
                    Location = "Library - Library, 2nd Floor",
                    RoomBuilding = "LIB-201",
                    ReportedDate = new DateTime(2025, 11, 2, 13, 20, 0),
                    Status = ReportStatus.Pending,
                    ImagePath = "chair_broken.jpg",
                    ReportedByName = "John Doe"
                },
                new Report
                {
                    AssetName = "Projector",
                    AssetType = "Equipment",
                    Description = "Projector is not turning on. Tried different power outlets but no response.",
                    Location = "Classroom D - Room 304",
                    RoomBuilding = "BLDG-304",
                    ReportedDate = new DateTime(2025, 11, 1, 10, 52, 0),
                    Status = ReportStatus.InProgress,
                    ImagePath = "projector.jpg",
                    ReportedByName = "Jane Smith"
                }
            };

            UpdateCounts();
        }

        private void UpdateCounts()
        {
            PendingCount = Reports.Count(r => r.Status == ReportStatus.Pending);
            InProgressCount = Reports.Count(r => r.Status == ReportStatus.InProgress);
            CompletedCount = Reports.Count(r => r.Status == ReportStatus.Completed);
        }

        [RelayCommand]
        private async Task ViewReportDetails(Report report)
        {
            if (report == null)
                return;

            await Shell.Current.DisplayAlert(
                report.AssetName,
                $"Status: {report.Status}\n\n{report.Description}\n\nLocation: {report.Location}",
                "OK");
        }

        [RelayCommand]
        private async Task Refresh()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                LoadReports();
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
