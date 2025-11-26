using CommunityToolkit.Mvvm.ComponentModel;

namespace campusasset.ViewModels
{
    /// <summary>
    /// Base ViewModel class that provides common properties and functionality
    /// for all ViewModels in the application.
    /// </summary>
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string title = string.Empty;
    }
}
