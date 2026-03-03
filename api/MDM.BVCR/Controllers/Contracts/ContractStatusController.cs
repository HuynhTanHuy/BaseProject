using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Contracts;
using MDM.BVCR.Services.Contracts.ContractStatus;
using MDM.BVCR.Services.DataUpdate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Contracts
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/ContractStatuss")]
    [ApiController]
    [Authorize]
    public class ContractStatusController(IContractStatusService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<ContractStatusViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
