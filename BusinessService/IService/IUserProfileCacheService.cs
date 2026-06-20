using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.NonEntity;
namespace BusinessService.IService
{
    public interface IUserProfileCacheService
    {
        Task SetAsync(string sessionKey, UserProfileCache profile, CancellationToken ct = default);
        Task<UserProfileCache?> GetAsync(string sessionKey, CancellationToken ct = default);
        Task RemoveAsync(string sessionKey, CancellationToken ct = default);
    }
}
