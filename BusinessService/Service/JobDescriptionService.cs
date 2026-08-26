using ApplicationGate.AdoConnection;
using ApplicationGate.Configuration;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System.Data;
using System.Net.Http.Json;
using System.Text.Json;

namespace BusinessService.Service
{
    public sealed class JobDescriptionService : IJobDescriptionService
    {
        private const string ConfigurationKeyword = "AutoJobDescription";
        private readonly HttpClient _httpClient;
        private readonly ISpExecutor _spExecutor;

        public JobDescriptionService(HttpClient httpClient, ISpExecutor spExecutor)
        {
            _httpClient = httpClient;
            _spExecutor = spExecutor;
        }

        public async Task<JobDescriptionApiResponse> GenerateAsync(
            JobDescriptionApiPayload payload,
            CancellationToken cancellationToken = default)
        {
            var configuration = await GetConfigurationAsync(cancellationToken);

            using var request = new HttpRequestMessage(HttpMethod.Post, configuration.ApiUrl)
            {
                Content = JsonContent.Create(payload)
            };

            if (!string.IsNullOrWhiteSpace(configuration.ApiKey))
            {
                request.Headers.TryAddWithoutValidation(
                    "X-Internal-API-Key",
                    configuration.ApiKey);
            }

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Job description provider returned HTTP {(int)response.StatusCode}: " +
                    $"{responseContent}",
                    null,
                    response.StatusCode);
            }

            var result = JsonSerializer.Deserialize<JobDescriptionApiResponse>(responseContent);
            return result ?? throw new InvalidOperationException(
                "Job description provider returned an empty or invalid response.");
        }

        private async Task<ApiConfigurationDto> GetConfigurationAsync(CancellationToken cancellationToken)
        {
            var command = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_GetApiConfiguration
            };
            command.AddParameter("@Keyword", ConfigurationKeyword);

            var table = await _spExecutor.ExecuteParametrizeCommandAsync(command, cancellationToken);
            if (table.Rows.Count == 0)
            {
                throw new KeyNotFoundException(
                    $"Active API configuration '{ConfigurationKeyword}' was not found.");
            }

            var row = table.Rows[0];
            var apiUrl = row.Field<string>("ApiUrl");
            if (string.IsNullOrWhiteSpace(apiUrl) ||
                !Uri.TryCreate(apiUrl, UriKind.Absolute, out _))
            {
                throw new InvalidOperationException("The configured job description API URL is invalid.");
            }

            return new ApiConfigurationDto
            {
                Id = row.Field<int>("Id"),
                Name = row.Field<string>("Name") ?? string.Empty,
                ApiUrl = apiUrl,
                ApiKey = row.Field<string?>("ApiKey")
            };
        }
    }
}
