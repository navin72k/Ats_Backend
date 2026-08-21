using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;

namespace BusinessService.IService
{
    public interface IJobDescriptionService
    {
        Task<JobDescriptionApiResponse> GenerateAsync(
            JobDescriptionApiPayload payload,
            CancellationToken cancellationToken = default);
    }
}
