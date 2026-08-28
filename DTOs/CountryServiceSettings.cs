using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace azure_api_application.DTOs
{
    public class CountryServiceSettings
    {
        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl {  get; set; } = string.Empty;
    }
}
