using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.GoodsReceivedNoteEquipments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsReceivedNoteEquipments")]
    [ApiController]
    [Authorize]
    public class GoodsReceivedNoteEquipmentController(IGoodsReceivedNoteEquipmentService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsReceivedNoteEquipmentViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
