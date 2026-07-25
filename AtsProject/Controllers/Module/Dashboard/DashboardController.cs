using AtsProject.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BaseApplication.Dashboard;
using System.Security.Claims;
using AtsProject.Controllers.Module.Dashboard.Request;
using AtsProject.Controllers.Module.Dashboard.Response;

namespace AtsProject.Controllers.Module.Dashboard
{
    [Route("api/v1/Dashboard")]
    [ApiController]
    public class DashboardController : BaseController
    {
        private readonly DashboardSummary _dashboardSummary;
        private readonly DashboardAnalyticsService _dashboardAnalyticsService;

        public DashboardController(
            DashboardSummary dashboardSummary,
            DashboardAnalyticsService dashboardAnalyticsService)
        {
            _dashboardSummary = dashboardSummary;
            _dashboardAnalyticsService = dashboardAnalyticsService;
        }
        [HttpGet]
        [Route("GetDashboardSummary")]
        public async Task<IActionResult> GetDashboardSummary(CancellationToken cancellationToken)
        {
            var companyId = User.FindFirstValue("companyId");
            if (string.IsNullOrWhiteSpace(companyId))
            {
                return Unauthorized("The authenticated token does not contain a companyId claim.");
            }

            var summary = await _dashboardSummary.GetDashboardSummaryAsync(
                companyId,
                cancellationToken);
            return Ok(summary);
        }

        [HttpGet]
        [Route("GetDashboardAnalytics")]
        [ProducesResponseType(typeof(BusinessModelLayer.NonEntity.DashboardAnalyticsResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(DashboardErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetDashboardAnalytics(
            [FromQuery] GetDashboardAnalyticsRequest request,
            CancellationToken cancellationToken)
        {
            var companyClaim = User.FindFirstValue("companyId");
            var roleClaim = User.FindFirstValue(ClaimTypes.Role);
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(companyClaim) ||
                !int.TryParse(roleClaim, out var role) ||
                !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            if (role is < 1 or > 3)
            {
                return Forbid();
            }

            var requestedCompanyId = string.IsNullOrWhiteSpace(request.CompanyId)
                ? null
                : request.CompanyId.Trim();

            if (role != 1 &&
                requestedCompanyId is not null &&
                !string.Equals(requestedCompanyId, companyClaim, StringComparison.Ordinal))
            {
                return Forbid();
            }

            var effectiveCompanyId = role == 1 && requestedCompanyId is not null
                ? requestedCompanyId
                : companyClaim;

            try
            {
                var response = await _dashboardAnalyticsService.GetDashboardAnalyticsAsync(
                    effectiveCompanyId,
                    role,
                    userId,
                    request.FromDate,
                    request.ToDate,
                    request.TimeZone,
                    cancellationToken);

                return Ok(response);
            }
            catch (DashboardAnalyticsValidationException exception)
            {
                return BadRequest(new DashboardErrorResponse
                {
                    Code = exception.Code,
                    Message = exception.Message,
                    CorrelationId = HttpContext.TraceIdentifier,
                    Errors = exception.Errors
                });
            }
        }
    }
}
