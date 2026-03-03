using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteConsumableMaterials;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsReceivedNoteConsumableMaterials")]
    [ApiController]
    [Authorize]
    public class GoodsReceivedNoteConsumableMaterialController(IGoodsReceivedNoteConsumableMaterialService service)
        : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsReceivedNoteConsumableMaterialViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
