using azure_api_application.DTOs;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace azure_api_application.Services
{
    public class CountryService
    {
        private readonly CountryServiceSettings _settings;
        private readonly HttpClient _httpClient;

        public CountryService(IOptions<CountryServiceSettings> settings, HttpClient httpClient)
        {
            _settings = settings.Value;
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_settings.ApiKey}");
            _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
        }

        public async Task<JsonElement?> GetCountry(string countryName)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<JsonElement>($"?q={countryName}");
            }catch(Exception ex)
            {
                return null;
            }
        }
    }
}
