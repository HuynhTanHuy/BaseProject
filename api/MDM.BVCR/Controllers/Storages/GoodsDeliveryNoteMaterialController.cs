using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.GoodsDeliveryNoteMaterials;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsDeliveryNoteMaterials")]
    [ApiController]
    [Authorize]
    public class GoodsDeliveryNoteMaterialController(IGoodsDeliveryNoteMaterialService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsDeliveryNoteMaterialViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
