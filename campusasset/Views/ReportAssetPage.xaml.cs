using campusasset.ViewModels;

namespace campusasset.Views
{
    public partial class ReportAssetPage : ContentPage
    {
        public ReportAssetPage(ReportAssetViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        private async void OnBackTapped(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
