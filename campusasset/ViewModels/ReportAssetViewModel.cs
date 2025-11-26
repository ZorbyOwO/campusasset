using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using campusasset.Models;

namespace campusasset.ViewModels
{
    public partial class ReportAssetViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string assetName = string.Empty;

        [ObservableProperty]
        private string assetType = "Equipment";

        [ObservableProperty]
        private string problemDescription = string.Empty;

        [ObservableProperty]
        private string roomBuilding = string.Empty;

        [ObservableProperty]
        private string gpsLocation = string.Empty;

        [ObservableProperty]
        private string photoPath = string.Empty;

        [ObservableProperty]
        private string videoPath = string.Empty;

        public List<string> AssetTypes { get; } = new List<string> 
        { 
            "Equipment", 
            "Furniture", 
            "Facility", 
            "Electronics",
            "Other" 
        };

        public ReportAssetViewModel()
        {
            Title = "Report Asset Issue";
        }

        [RelayCommand]
        private async Task CaptureCurrentLocation()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                // TODO: Implement actual GPS location capture
                // For now, use mock location
                GpsLocation = "14.5995° N, 120.9842° E";
                
                await Shell.Current.DisplayAlert("Success", "Location captured successfully", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task AddPhoto()
        {
            try
            {
                // TODO: Implement photo capture/selection
                await Shell.Current.DisplayAlert("Info", "Photo capture will be implemented", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task AddVideo()
        {
            try
            {
                // TODO: Implement video capture/selection
                await Shell.Current.DisplayAlert("Info", "Video capture will be implemented", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task SubmitReport()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                // Validate inputs
                if (string.IsNullOrWhiteSpace(AssetName))
                {
                    await Shell.Current.DisplayAlert("Error", "Please enter asset name", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ProblemDescription))
                {
                    await Shell.Current.DisplayAlert("Error", "Please describe the problem", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(RoomBuilding))
                {
                    await Shell.Current.DisplayAlert("Error", "Please enter room/building number", "OK");
                    return;
                }

                // TODO: Save report to database/service
                var report = new Report
                {
                    AssetName = AssetName,
                    AssetType = AssetType,
                    Description = ProblemDescription,
                    RoomBuilding = RoomBuilding,
                    GpsLocation = GpsLocation,
                    ImagePath = PhotoPath,
                    VideoPath = VideoPath,
                    Status = ReportStatus.Pending
                };

                await Shell.Current.DisplayAlert("Success", "Report submitted successfully!", "OK");
                
                // Navigate back
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
