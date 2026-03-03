using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using MDM.BVCR.Services.Suppliers.Places;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Suppliers
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Places")]
    [ApiController]
    [Authorize]
    public class PlaceController(IPlaceService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IActionResult> Get()
        {
            var result = await service.GetAll();
            return Ok(result);
        }
        [HttpGet("Grouped")]
        public async Task<IActionResult> GetGrouped()
        {
            var result = await service.Grouped();
            return Ok(new { value = result });
        }
    }
}
