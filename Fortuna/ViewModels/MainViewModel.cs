using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Fortuna.Models;
using Fortuna.Services;
using System.Collections.ObjectModel;
using Fortuna.Views;


namespace Fortuna.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly DataService dataService;

        [ObservableProperty]
        private ObservableCollection<Prophecy> recentProphecies;

        [ObservableProperty]
        private string currentProphecy = "Нажми, щоб отримати передбачення..";

        [ObservableProperty]
        private string userName = "Друже";

        private readonly string[] prophecyTemplates = new[] {
        "Сьогодні тебе чекає несподівана зустріч!",
        "Удача посміхнеться тобі в найближчий час.",
        "Твоя мрія скоро здійсниться!",
        "Зірки радять бути обережним з новими знайомствами.",
        "Сьогодні твій щасливий день!",
        "Тебе чекає цікава пригода.",
        "Хтось думає про тебе прямо зараз.",
        "Найближчим часом отримаєш приємну новину.",
        "Твоя наполегливість принесе результат.",
        "Сьогодні ідеальний день для нових починань!",
        "Зірки кажуть: 'Ризикуй і виграєш!'",
        "Тебе чекає несподіваний подарунок.",
        "Найближчим часом зустрінеш цікаву людину.",
        "Твої зусилля відкриють нові можливості.",
        "Доля готує для тебе приємний сюрприз.",
        "Скоро ти отримаєш відповідь, на яку чекав.",
        "Твоє серце знайде гармонію.",
        "Завтра принесе несподівану радість.",
        "Ти зустрінеш людину, яка змінить твоє життя.",
        "Твої ідеї знайдуть підтримку.",
        "Сьогодні варто довіритися інтуїції.",
        "Найближчим часом здійсниться давня мрія.",
        "Зірки обіцяють тобі новий початок.",
        "Твоє бажання збудеться через 7 днів.",
        "Удача на твоєму боці!" };

        public MainViewModel()
        {
            dataService = new DataService();
            RecentProphecies = new ObservableCollection<Prophecy>();

            LoadUserData();
        }

        //Завдання 1. Завантажувати дані при створенні об'єкта MainViewModel
        // 2. Завантажувати пророцтва
        // 3. Отримати ім'я користувача з Preferences
        // 4. Команди Згенерувати пророцта, Відкрити стоірнку з історіями,  Кнопка виходу
        //
        private async void LoadUserData()
        {
            UserName = Preferences.Get("CurrentUserName", "Друже");

            await LoadProphecies();
        }

        private async Task LoadProphecies()
        {
            var email = Preferences.Get("CurrentUserEmail", string.Empty);
            if (string.IsNullOrEmpty(email))
                return;

            var allProphecies = await dataService.LoadPropherciesAsync();

            var userProphecies = allProphecies
                .Where(p => p.UserEmail == email)
                .OrderByDescending(p => p.Date)
                .Take(5)
                .ToList();

            RecentProphecies.Clear();

            foreach (var prophecy in userProphecies)
            {
                RecentProphecies.Add(prophecy);
            }
        }

        [RelayCommand]
        private async Task GenerateProphecy()
        {
            var random = new Random();

            var index = random.Next(prophecyTemplates.Length);

            CurrentProphecy = prophecyTemplates[index];

            var prophecy = new Prophecy
            {
                Text = CurrentProphecy,
                Date = DateTime.Now,
                UserEmail = Preferences.Get("CurrentUserEmail", string.Empty)
            };

            var allProphecies = await dataService.LoadPropherciesAsync();
            allProphecies.Add(prophecy);
            await dataService.SavePropherciesAsync(allProphecies);

            await LoadProphecies();
        }

        [RelayCommand]
        private async Task GoToHistory()
        {
            await Shell.Current.GoToAsync(nameof(HistoryPage));
        }

        [RelayCommand]
        private async Task Logout()
        {
            bool result = await Shell.Current.DisplayAlert(
                "Вихід",
                "Ви впевнені, що хочете вийти?",
                "Так",
                "Ні");

            if (result)
            {
                Preferences.Clear();

                await Shell.Current.GoToAsync($"///{nameof(LoginPage)}");
            }
        }
        [RelayCommand]
        private void ToggleTheme()
        {
            var merged = Application.Current.Resources.MergedDictionaries;

            if (merged.Any(d => d is Fortuna.Resources.Themes.NightTheme))
            {
                merged.Clear();
                merged.Add(new Fortuna.Resources.Themes.LightTheme());
            }
            else
            {
                merged.Clear();
                merged.Add(new Fortuna.Resources.Themes.NightTheme());
            }
        }

    }
}
