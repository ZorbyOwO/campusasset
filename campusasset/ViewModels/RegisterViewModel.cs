using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using campusasset.Models;

namespace campusasset.ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string fullName = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private UserRole selectedRole = UserRole.Student;

        public List<string> Roles { get; } = new List<string> { "Student", "Staff" };

        public RegisterViewModel()
        {
            Title = "Register";
        }

        [RelayCommand]
        private async Task Register()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                // Validate inputs
                if (string.IsNullOrWhiteSpace(FullName))
                {
                    await Shell.Current.DisplayAlert("Error", "Please enter your full name", "OK");
                    return;
                }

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

                // TODO: Implement actual registration logic
                // For now, show success and navigate to sign in
                await Shell.Current.DisplayAlert("Success", "Account created successfully!", "OK");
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

        [RelayCommand]
        private async Task NavigateToSignIn()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
