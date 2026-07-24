using System.Net;
using System.Net.Http.Json;

namespace CRM.Web.Services
{
    public class ApiClient<TReadDto, TCreateDto, TUpdateDto>
    {
        private readonly HttpClient _httpClient;
        private readonly string _resourcePath;

        public ApiClient(HttpClient httpClient, string resourcePath)
        {
            _httpClient = httpClient;
            _resourcePath = resourcePath;
        }

        public async Task<List<TReadDto>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync(_resourcePath);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<TReadDto>>() ?? new List<TReadDto>();
        }

        public async Task<TReadDto?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_resourcePath}/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return default;
            }
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TReadDto>();
        }

        public async Task<TReadDto?> CreateAsync(TCreateDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(_resourcePath, dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TReadDto>();
        }

        public async Task UpdateAsync(int id, TUpdateDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"{_resourcePath}/{id}", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_resourcePath}/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}