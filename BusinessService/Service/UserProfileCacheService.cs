using BusinessModelLayer.NonEntity;
using BusinessService.IService;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace BusinessService.Service
{
    public class UserProfileCacheService(IDistributedCache cache): IUserProfileCacheService
    {
        private static string Key(string sessionKey) => $"user-profile:{sessionKey}";
        public async Task SetAsync(string sessionKey, UserProfileCache profile, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(profile);

            var options = new DistributedCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(30),       // resets countdown on each access
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(8) // hard cap regardless of activity
            };

            await cache.SetStringAsync(Key(sessionKey), json, options, ct);
        }

        public async Task<UserProfileCache?> GetAsync(string sessionKey, CancellationToken ct = default)
        {
            var json = await cache.GetStringAsync(Key(sessionKey), ct);
            return json is null ? null : JsonSerializer.Deserialize<UserProfileCache>(json);
        }

        public async Task RemoveAsync(string sessionKey, CancellationToken ct = default)
        {
            await cache.RemoveAsync(Key(sessionKey), ct);
        }
    }
}
