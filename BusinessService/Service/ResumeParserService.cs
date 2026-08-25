using ApplicationGate.AdoConnection;
using ApplicationGate.Configuration;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using System.Data;
using System.Net.Http.Headers;
using System.Text.Json;

namespace BusinessService.Service
{
    public sealed class ResumeParserService : IResumeParserService
    {
        private const string ConfigurationKeyword = "ResumeParser";
        private readonly HttpClient _httpClient;
        private readonly ISpExecutor _spExecutor;

        public ResumeParserService(HttpClient httpClient, ISpExecutor spExecutor)
        {
            _httpClient = httpClient;
            _spExecutor = spExecutor;
        }

        public async Task<JsonElement> ParseAsync(
            ResumeParseDto request,
            CancellationToken cancellationToken = default)
        {
            var configuration = await GetConfigurationAsync(cancellationToken);

            using var multipartContent = new MultipartFormDataContent();
            using var fileContent = new StreamContent(request.FileStream);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.TryParse(request.ContentType, out var mediaType)
                ? mediaType
                : new MediaTypeHeaderValue("application/octet-stream");

            multipartContent.Add(fileContent, "file", request.FileName);
            multipartContent.Add(new StringContent(request.Language), "language");
            multipartContent.Add(
                new StringContent(request.IncludeRawText.ToString().ToLowerInvariant()),
                "include_raw_text");

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, configuration.ApiUrl)
            {
                Content = multipartContent
            };

            if (!string.IsNullOrWhiteSpace(configuration.ApiKey))
            {
                httpRequest.Headers.TryAddWithoutValidation("X-API-Key", configuration.ApiKey);
            }

            using var response = await _httpClient.SendAsync(
                httpRequest,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Resume parser provider returned HTTP {(int)response.StatusCode}.",
                    null,
                    response.StatusCode);
            }

            await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(
                responseStream,
                cancellationToken: cancellationToken);

            return document.RootElement.Clone();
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
                throw new InvalidOperationException("The configured resume parser API URL is invalid.");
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
