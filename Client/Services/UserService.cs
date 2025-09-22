using mini_ecom.Shared;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace mini_ecom.Client.Services
{
    public class UserService
    {
        private readonly HttpClient _http;

        public UserService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<User>?> GetUsers()
        {
            return await _http.GetFromJsonAsync<List<User>>("api/users");
        }

        public async Task UpdateUser(User user)
        {
            await _http.PutAsJsonAsync($"api/users/{user.Id}", user);
        }

        public async Task DeleteUser(int id)
        {
            await _http.DeleteAsync($"api/users/{id}");
        }
    }
}
