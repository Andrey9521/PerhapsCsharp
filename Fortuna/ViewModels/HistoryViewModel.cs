using CommunityToolkit.Mvvm.ComponentModel;
using Fortuna.Models;
using Fortuna.Services;
using System.Collections.ObjectModel;

namespace Fortuna.ViewModels
{
    public partial class HistoryViewModel : ObservableObject
    {
        private readonly DataService dataService;

        [ObservableProperty]
        private ObservableCollection<Prophecy> userProphecies;

        public HistoryViewModel()
        {
            dataService = new DataService();
            UserProphecies = new ObservableCollection<Prophecy>();

            LoadHistory();
        }

        private async void LoadHistory()
        {
            var email = Preferences.Get("CurrentUserEmail", string.Empty);
            if (string.IsNullOrEmpty(email))
                return;

            var allProphecies = await dataService.LoadPropherciesAsync();

            var userHistory = allProphecies
                .Where(p => p.UserEmail == email)
                .OrderByDescending(p => p.Date)
                .ToList();

            UserProphecies.Clear();
            foreach (var prophecy in userHistory)
            {
                UserProphecies.Add(prophecy);
            }
        }
    }
}