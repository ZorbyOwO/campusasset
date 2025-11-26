using campusasset.ViewModels;

namespace campusasset.Views
{
    public partial class ViewMyReportsPage : ContentPage
    {
        public ViewMyReportsPage(ViewMyReportsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private async void OnBackTapped(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
