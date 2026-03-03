using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Storages")]
    [ApiController]
    [Authorize]
    public class StorageController(IStorageService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<StorageViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
