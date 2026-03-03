using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.AuditLogs;
using MDM.BVCR.Services.AuditLogs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.AuditLogs;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/AuditLogs")]
[ApiController]
[Authorize]
public class AuditLogController(IAuditLogService service) : OdataBaseController
{
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<AuditLogViewModel>> Get()
    {
        return await service.GetAll();
    }
}