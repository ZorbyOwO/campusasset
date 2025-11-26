using campusasset.ViewModels;

namespace campusasset.Views
{
    public partial class SignInPage : ContentPage
    {
        public SignInPage(SignInViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
