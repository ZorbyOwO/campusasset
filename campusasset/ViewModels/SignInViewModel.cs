using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace campusasset.ViewModels
{
    public partial class SignInViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        public SignInViewModel()
        {
            Title = "Sign In";
        }

        [RelayCommand]
        private async Task SignIn()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                // Validate inputs
                if (string.IsNullOrWhiteSpace(Email))
                {
                    await Shell.Current.DisplayAlert("Error", "Please enter your email", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    await Shell.Current.DisplayAlert("Error", "Please enter your password", "OK");
                    return;
                }

                // TODO: Implement actual authentication logic
                // For now, navigate to main menu based on user role
                
                // Navigate to Main Page with user data
                var navigationParameter = new Dictionary<string, object>
                {
                    { "UserEmail", Email }
                };
                await Shell.Current.GoToAsync("///MainPage", navigationParameter);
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
        private async Task NavigateToRegister()
        {
            await Shell.Current.GoToAsync("RegisterPage");
        }
    }
}
