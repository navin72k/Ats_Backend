using ApplicationGate.Entities;
using BusinessModelLayer.NonEntity;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace BaseApplication.ProfileData
{
    public  class GetLogedUserProfile
    {
        private readonly IUserProfileCacheService _profileCache;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetLogedUserProfile(
            IUserProfileCacheService profileCache,
            IHttpContextAccessor httpContextAccessor)
        {
            _profileCache = profileCache;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserProfileCache> GetMyProfile()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim is null || !int.TryParse(userIdClaim, out var userId))
            {
                return new UserProfileCache();
            }

            var profile = await _profileCache.GetAsync(userId.ToString());
            return profile ?? new UserProfileCache();
        }
        public string? GetUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim is null || !int.TryParse(userIdClaim, out _))
                return null;

            return userIdClaim; // Already have it from the claim
        }
    }
}