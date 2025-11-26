using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using campusasset.Models;
using campusasset.Views;
using System.Collections.ObjectModel;

namespace campusasset.ViewModels
{
    public partial class MainPageViewModel : BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        private string userName = "User";

        [ObservableProperty]
        private string userInitial = "U";

        [ObservableProperty]
        private bool isAdmin;

        [ObservableProperty]
        private int pendingCount;

        [ObservableProperty]
        private int inProgressCount;

        [ObservableProperty]
        private int completedCount;

        public ObservableCollection<Report> RecentActivity { get; } = new();

        public MainPageViewModel()
        {
            Title = "Home";
            LoadMockData();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("UserEmail"))
            {
                string email = query["UserEmail"] as string ?? "";
                UpdateUserState(email);
            }
        }

        private void UpdateUserState(string email)
        {
            // Set Admin Status
            IsAdmin = email.Equals("123@gmail.com", StringComparison.OrdinalIgnoreCase);

            // Set User Name (use part before @ as name for now)
            if (!string.IsNullOrWhiteSpace(email))
            {
                var parts = email.Split('@');
                if (parts.Length > 0)
                {
                    UserName = parts[0];
                    if (UserName.Length > 0)
                        UserInitial = UserName[0].ToString().ToUpper();
                }
            }
        }

        private void LoadMockData()
        {
            // Mock Stats
            PendingCount = 1;
            InProgressCount = 1;
            CompletedCount = 1;

            // Mock Recent Activity
            RecentActivity.Clear();
            RecentActivity.Add(new Report
            {
                AssetName = "Broken Projector",
                ReportedDate = new DateTime(2025, 11, 2),
                Status = ReportStatus.Pending
            });
            RecentActivity.Add(new Report
            {
                AssetName = "Classroom Chair",
                ReportedDate = new DateTime(2025, 11, 1),
                Status = ReportStatus.InProgress
            });
            RecentActivity.Add(new Report
            {
                AssetName = "Computer Lab Monitor",
                ReportedDate = new DateTime(2025, 10, 28),
                Status = ReportStatus.Completed
            });
        }

        [RelayCommand]
        private async Task NavigateToReportAsset()
        {
            await Shell.Current.GoToAsync(nameof(ReportAssetPage));
        }

        [RelayCommand]
        private async Task NavigateToMyReports()
        {
            await Shell.Current.GoToAsync(nameof(ViewMyReportsPage));
        }

        [RelayCommand]
        private async Task NavigateToAdminDashboard()
        {
            if (!IsAdmin) return;
            await Shell.Current.GoToAsync(nameof(AdminDashboardPage));
        }

        [RelayCommand]
        private async Task SignOut()
        {
            // Navigate back to Sign In page
            await Shell.Current.GoToAsync("///SignInPage");
        }
    }
}
