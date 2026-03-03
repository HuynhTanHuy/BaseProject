using MDM.BVCR.Services.Dashboards.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MDM.BVCR.Controllers.Dashboards
{
    [Route("api/Dashboard")]
    [ApiController]
    public class LifecycleDashboardController : ControllerBase
    {
        private readonly ILifecycleDashboardService _dashboardService;

        public LifecycleDashboardController(ILifecycleDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }
        [HttpGet("MonthlyLifecycle")]
        public async Task<IActionResult> MonthlyLifecycle([FromQuery] int year)
        {
            var result = await _dashboardService.MonthlyLifecycle(year);
            return Ok(new { value = result });
        }
        [HttpGet("AnnualRepairRequestByDepartment")]
        public async Task<IActionResult> AnnualRepairRequestByDepartment([FromQuery] int year)
        {
            var result = await _dashboardService.AnnualRepairRequestByDepartment(year);
            return Ok(new { value = result });
        }
    }
}
