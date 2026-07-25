using AtsProject.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BaseApplication.Dashboard;
using System.Security.Claims;
namespace AtsProject.Controllers.Module.Dashboard
{
    [Route("api/v1/Dashboard")]
    [ApiController]
    public class DashboardController : BaseController
    {
        public readonly DashboardSummary dashboardSummary;
        public DashboardController(DashboardSummary dashboardSummary)
        {
            this.dashboardSummary = dashboardSummary;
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

            var summary = await dashboardSummary.GetDashboardSummaryAsync(
                companyId,
                cancellationToken);
            return Ok(summary);
        }
    }
}
