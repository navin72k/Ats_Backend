using AtsProject.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BaseApplication.Dashboard;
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
        public async Task<IActionResult> GetDashboardSummary()
        {
            var summary = await dashboardSummary.GetDashboardSummaryAsync();
            return Ok(summary);
        }
    }
}
