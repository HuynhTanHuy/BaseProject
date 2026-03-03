using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.LiquidationEquipments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/LiquidationEquipments")]
    [ApiController]
    [Authorize]
    public class LiquidationEquipmentController(ILiquidationEquipmentService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<LiquidationEquipmentViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
