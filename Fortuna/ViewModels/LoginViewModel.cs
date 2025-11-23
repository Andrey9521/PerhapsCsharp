
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Fortuna.Models;
using Fortuna.Services;
using System.Collections.ObjectModel;
using Fortuna.Views;

namespace Fortuna.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly DataService dataService;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        public LoginViewModel()
        {
            dataService = new DataService();
        }

        [RelayCommand]
        private async Task Login()
        {
            if(string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlert("Помилка", "Будь ласка, введіть електронну пошту та пароль.", "OK");
                return;
            }
            var users = await dataService.LoadUsersAsync();
            var user = users.FirstOrDefault(u => u.Email == Email && u.Password == Password);
            if (user == null)
            {
                await Shell.Current.DisplayAlert("Помилка", "Неправильна електронна пошта або пароль.", "OK");
            }
            Preferences.Set("CurrentUserEmail", user.Email);
            Preferences.Set("CurrentUserName", user.Name);
            await Shell.Current.GoToAsync(nameof(MainPage));
        }
        [RelayCommand]
        private async Task GoToRegister()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage));
        }
    }


}
