using System.Net.Http;
using System.Text.Json;
using MiPrimerAPI.Services.ExternalModels;

namespace MiPrimerAPI.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _httpClient;

        public ExternalApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Devuelve lista de usuarios deserializados (reqres.in sample)
        public async Task<List<User>> GetUsersAsync(int page = 1)
        {
            var url = $"https://reqres.in/api/users?page={page}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var users = JsonSerializer.Deserialize<UserResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return users?.Data ?? new List<User>();
        }
    }
}

