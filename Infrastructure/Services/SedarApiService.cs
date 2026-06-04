using Application.Common.Interfaces;
using Application.Features.SedarSync.DTOs;
using System.Net.Http.Json;

namespace Infrastructure.Services
{
    public class SedarApiService : ISedarApiService
    {
        private readonly HttpClient _httpClient;

        public SedarApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<SedarDTO> SyncAll()
        {
            var response = await _httpClient.GetFromJsonAsync<SedarDTO>("internal/employees?pagination=none&page=1&per_page=10&search=");

            if (response == null)
            {
                throw new Exception("Failed to fetch data from Sedar API.");
            }

            return response;
        }
    }
}
