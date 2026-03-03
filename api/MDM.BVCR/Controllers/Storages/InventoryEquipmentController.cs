using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.InventoryEquipments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/InventoryEquipments")]
    [ApiController]
    [Authorize]
    public class InventoryEquipmentController(IInventoryEquipmentService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<InventoryEquipmentViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        [Route("/odata/InventoryEquipments/Check")]
        public async Task<IActionResult> Check([FromBody] List<PostInventoryEquipmentStatusViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Check(models);
                if (resultObject != null)
                {
                    return Ok(new { message = "Create successful", data = resultObject });
                }
                return NotFound(new { message = "No matching record found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }
    }
}
