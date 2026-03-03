using MDM.BVCR.Services.Dashboards.Equipments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MDM.BVCR.Controllers.Dashboards
{
    [ApiController]
    [Route("api/Dashboard")]
    public class EquipmentDashboardController : ControllerBase
    {
        private readonly IEquipmentDashboardService _dashboardService;

        public EquipmentDashboardController(IEquipmentDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("EquipmentByDepartment")]
        public async Task<IActionResult> GetEquipmentByDepartment()
        {
            var result = await _dashboardService.GetEquipmentByDepartmentAsync();
            return Ok(new { value = result });
        }

        [HttpGet("EquipmentByGroup")]
        public async Task<IActionResult> GetEquipmentByGroup()
        {
            var result = await _dashboardService.GetEquipmentByGroupAsync();
            return Ok(new { value = result });
        }

        [HttpGet("TopRepairedEquipment")]
        public async Task<IActionResult> GetTopRepairedEquipments()
        {
            var result = await _dashboardService.GetTopRepairedEquipmentsAsync();
            return Ok(new { value = result });
        }

        [HttpGet("EquipmentByStatus")]
        public async Task<IActionResult> GetEquipmentByStatus()
        {
            var result = await _dashboardService.GetEquipmentByStatusAsync();
            return Ok(new { value = result });
        }
        [HttpGet("EquipmentByCondition")]
        public async Task<IActionResult> GetEquipmentByCondition()
        {
            var result = await _dashboardService.GetEquipmentByConditionAsync();
            return Ok(new { value = result });
        }

    }

}
