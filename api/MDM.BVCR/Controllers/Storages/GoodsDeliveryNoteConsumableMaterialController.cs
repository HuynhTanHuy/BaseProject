using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.GoodsDeliveryNoteConsumableMaterials;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsDeliveryNoteConsumableMaterials")]
    [ApiController]
    [Authorize]
    public class GoodsDeliveryNoteConsumableMaterialController(IGoodsDeliveryNoteConsumableMaterialService service)
        : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsDeliveryNoteConsumableMaterialViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
