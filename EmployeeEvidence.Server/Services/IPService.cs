using EmployeeEvidence.Server.Services.Abstractions;
using System.Text.Json;

namespace EmployeeEvidence.Server.Services
{
    public class IPService : IIPService
    {
        private const string ApiUrl = "https://api.country.is/";

        private readonly ILogger<IPService> _logger;
        private readonly HttpClient _httpClient;

        public IPService(ILogger<IPService> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<string> GetIPCountryCode(string ipAddress)
        {
            if (string.IsNullOrEmpty(ipAddress))
                return string.Empty;

            try
            {
                var response = await _httpClient.GetStringAsync($"{ApiUrl}{ipAddress}");
                if (string.IsNullOrEmpty(response))
                    return string.Empty;

                var jsonData = JsonDocument.Parse(response);
                var countryCode = jsonData.RootElement.GetProperty("country").GetString();

                return countryCode ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Unexpected error when getting IP country code for {ipAddress}");
                return string.Empty;
            }
        }
    }
}
