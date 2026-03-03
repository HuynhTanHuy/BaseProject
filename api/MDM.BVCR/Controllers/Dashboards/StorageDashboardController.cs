using MDM.BVCR.Services.Dashboards.Lifecycles;
using MDM.BVCR.Services.Dashboards.Storages;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MDM.BVCR.Controllers.Dashboards
{
    [Route("api/Dashboard")]
    [ApiController]
    public class StorageDashboardController : ControllerBase
    {
        private readonly IStorageDashboardService _dashboardService;

        public StorageDashboardController(IStorageDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }
        [HttpGet("MonthlyEquipmentStorage")]
        public async Task<IActionResult> MonthlyEquipmentStorage([FromQuery] int year)
        {
            var result = await _dashboardService.MonthlyEquipmentStorage(year);
            return Ok(new { value = result });
        }
    }
}
