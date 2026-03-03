using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.GoodsDeliveryNoteEquipments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsDeliveryNoteEquipments")]
    [ApiController]
    [Authorize]
    public class GoodsDeliveryNoteEquipmentController(IGoodsDeliveryNoteEquipmentService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsDeliveryNoteEquipmentViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
