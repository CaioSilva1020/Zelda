using ZeldaIntegrationApi.Models;
using System.Net.Http.Json;

namespace ZeldaIntegrationApi.Services
{
    public interface IZeldaService
    {
        Task<ZeldaApiResponse<List<Character>>?> GetCharactersAsync(int limit = 20, int page = 0, string? name = null);
        Task<ZeldaApiResponse<Character>?> GetCharacterByIdAsync(string id);
    }

    public class ZeldaService : IZeldaService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://zelda.fanapis.com/api/characters";

        public ZeldaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ZeldaApiResponse<List<Character>>?> GetCharactersAsync(int limit = 20, int page = 0, string? name = null)
        {
            var url = $"{BaseUrl}?limit={limit}&page={page}";
            if (!string.IsNullOrEmpty(name))
            {
                url += $"&name={name}";
            }

            var response = await _httpClient.GetFromJsonAsync<ZeldaApiResponse<List<Character>>>(url);
            return response;
        }

        public async Task<ZeldaApiResponse<Character>?> GetCharacterByIdAsync(string id)
        {
            var url = $"{BaseUrl}/{id}";
            var response = await _httpClient.GetFromJsonAsync<ZeldaApiResponse<Character>>(url);
            return response;
        }
    }
}
