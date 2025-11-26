using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using campusasset.Models;
using System.Collections.ObjectModel;

namespace campusasset.ViewModels
{
    public partial class AdminDashboardViewModel : BaseViewModel
    {
        [ObservableProperty]
        private ObservableCollection<Report> filteredReports = new();

        private List<Report> allReports = new();

        [ObservableProperty]
        private int totalReportsCount;

        [ObservableProperty]
        private int pendingCount;

        [ObservableProperty]
        private int inProgressCount;

        [ObservableProperty]
        private int completedCount;

        [ObservableProperty]
        private string selectedFilter = "All";

        public AdminDashboardViewModel()
        {
            Title = "Admin Dashboard";
            LoadMockData();
        }

        private void LoadMockData()
        {
            allReports = new List<Report>
            {
                new Report
                {
                    AssetName = "Classroom Projector",
                    AssetType = "Equipment",
                    Description = "Projector is not turning on. Tried different power outlets but no response.",
                    Location = "Main Building, Room 305",
                    RoomBuilding = "BLDG-305",
                    ReportedDate = new DateTime(2024, 11, 2, 14, 20, 0),
                    Status = ReportStatus.Pending,
                    ImagePath = "projector.jpg",
                    ReportedByName = "Sarah Johnson"
                },
                new Report
                {
                    AssetName = "Classroom Chair",
                    AssetType = "Furniture",
                    Description = "The back support is broken and makes a loud creaking noise when someone sits on it.",
                    Location = "Main Building, Room 201",
                    RoomBuilding = "BLDG-201",
                    ReportedDate = new DateTime(2024, 11, 1, 10, 30, 0),
                    Status = ReportStatus.InProgress,
                    ImagePath = "chair_broken.jpg",
                    ReportedByName = "John Doe"
                },
                new Report
                {
                    AssetName = "Computer Lab Monitor",
                    AssetType = "Equipment",
                    Description = "Screen flickering intermittently.",
                    Location = "Science Block, Lab 1",
                    RoomBuilding = "SCI-101",
                    ReportedDate = new DateTime(2024, 10, 28, 9, 15, 0),
                    Status = ReportStatus.Completed,
                    ImagePath = "monitor.jpg",
                    ReportedByName = "Mike Brown"
                }
            };

            UpdateStats();
            ApplyFilter();
        }

        private void UpdateStats()
        {
            TotalReportsCount = allReports.Count;
            PendingCount = allReports.Count(r => r.Status == ReportStatus.Pending);
            InProgressCount = allReports.Count(r => r.Status == ReportStatus.InProgress);
            CompletedCount = allReports.Count(r => r.Status == ReportStatus.Completed);
        }

        [RelayCommand]
        private void Filter(string filter)
        {
            SelectedFilter = filter;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            FilteredReports.Clear();
            var filtered = SelectedFilter switch
            {
                "Pending" => allReports.Where(r => r.Status == ReportStatus.Pending),
                "In Progress" => allReports.Where(r => r.Status == ReportStatus.InProgress),
                "Completed" => allReports.Where(r => r.Status == ReportStatus.Completed),
                _ => allReports
            };

            foreach (var report in filtered)
            {
                FilteredReports.Add(report);
            }
        }

        [RelayCommand]
        private async Task UpdateStatus(Report report)
        {
            if (report == null) return;

            if (report.Status == ReportStatus.Pending)
            {
                report.Status = ReportStatus.InProgress;
            }
            else if (report.Status == ReportStatus.InProgress)
            {
                report.Status = ReportStatus.Completed;
            }

            // Refresh list and stats
            UpdateStats();
            ApplyFilter(); // Re-apply filter to move item if needed or just refresh view
            
            // Force UI update for the specific item if needed, but ObservableCollection + INotifyPropertyChanged on Report (if implemented) should handle it.
            // Since Report model might not implement INPC, we might need to replace the item or reload.
            // For this simple mock, re-filtering works.
        }
    }
}
