using BusinessModelLayer.EntityDto;
using System.Text.Json;

namespace BusinessService.IService
{
    public interface IResumeParserService
    {
        Task<JsonElement> ParseAsync(
            ResumeParseDto request,
            CancellationToken cancellationToken = default);
    }
}
