using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Fortuna.Models;
using Fortuna.Services;

namespace Fortuna.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly DataService dataService;

        [ObservableProperty]
        private string name = string .Empty;
        [ObservableProperty]
        private string email = string.Empty;
        [ObservableProperty]
        private string password = string.Empty;
        [ObservableProperty]
        private string confirmPassword = string.Empty;

        public RegisterViewModel()
        {
            dataService = new DataService();
        }

        [RelayCommand]
        private async Task Register()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlert("Помилка", "Заповніть всі поля", "OK");
                return;
            } 
            if(Password.Length < 6)
            {
                await Shell.Current.DisplayAlert("Помилка", "Пароль повинен містити не менше 6 символів", "OK");
                return;
            }
            if (Password != ConfirmPassword)
            {
                await Shell.Current.DisplayAlert("Помилка", "Паролі не співпадають", "OK");
                return;
            }
            var users = await dataService.LoadUsersAsync();
            if (users.Any(u => u.Email == Email))
            {
                await Shell.Current.DisplayAlert("Помилка", "Користувач з таким email вже існує", "OK");
                return;
            }

            var newUser = new User
            {
                Name = Name,
                Email = Email,
                Password = Password
            };
            users.Add(newUser);
            await dataService.SaveUsersAsync(users);
            await Shell.Current.DisplayAlert("Успіх", "Реєстрація пройшла успішно", "OK");
            await Shell.Current.GoToAsync("..");

        }
        [RelayCommand]
        private async Task GoToLogin()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
