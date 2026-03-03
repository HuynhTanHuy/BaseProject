using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.GMDN;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Equipments.EquipmentGroups;
using MDM.BVCR.Services.Equipments.GMDN;
using MDM.BVCR.Services.Hospitals.Positions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Equipments
{
    [ApiController]
    [Route("odata/EquipmentGMDNs")]
    [Authorize]
    public class EquipmentGMDNController(
        IEquipmentGMDNService service,
        IDataUpdateService dataUpdateService
    ) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<EquipmentGMDNViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
