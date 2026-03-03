using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteMaterials;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsReceivedNoteMaterials")]
    [ApiController]
    [Authorize]
    public class GoodsReceivedNoteMaterialController(IGoodsReceivedNoteMaterialService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsReceivedNoteMaterialViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
