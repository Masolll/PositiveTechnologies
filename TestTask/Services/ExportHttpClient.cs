using TestTask.Contracts.Dtos;
using TestTask.Services.Interfaces;

namespace TestTask.Services
{
    public class ExportHttpClient : IExportHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _importUrl;

        public ExportHttpClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _importUrl = configuration["ExternalService:ImportUrl"] ?? throw new ArgumentNullException("ExternalService:ImportUrl");
        }

        public async Task ExportAsync(ExportTicketsRequest request, CancellationToken ct = default)
        {
            var response = await _httpClient.PostAsJsonAsync(
                _importUrl,
                request,
                ct);
            response.EnsureSuccessStatusCode();
        }
    }
}
