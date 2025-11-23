using Fortuna.Models;
using System.Text.Json;

namespace Fortuna.Services
{
    public class DataService
    {
        //шлях до збереження прородств
        private readonly string usersFilePath;
        private readonly string propheciesFilePath;

        public DataService()
        {
            var appDataPath = FileSystem.AppDataDirectory;
            usersFilePath = Path.Combine(appDataPath, "users.json");
            propheciesFilePath = Path.Combine(appDataPath, "prophecies.json");
        }

        public async Task SaveUsersAsync(List<User> users)
        {
            var json = JsonSerializer.Serialize(users);
            await File.WriteAllTextAsync(usersFilePath, json);
        }

        public async Task<List<User>> LoadUsersAsync()
        {
            if (!File.Exists(usersFilePath))
            {
                return new List<User>();
            }
            var json = await File.ReadAllTextAsync(usersFilePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public async Task SavePropherciesAsync(List<Prophecy> prophecies)
        {
            var json = JsonSerializer.Serialize(prophecies);
            await File.WriteAllTextAsync(propheciesFilePath, json);
        }

        public async Task<List<Prophecy>> LoadPropherciesAsync()
        {
            if (!File.Exists(propheciesFilePath))
            {
                return new List<Prophecy>();
            }
            var json = await File.ReadAllTextAsync(propheciesFilePath);
            return JsonSerializer.Deserialize<List<Prophecy>>(json) ?? new List<Prophecy>();
        }

    }
}
