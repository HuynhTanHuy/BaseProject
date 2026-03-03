using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Notifications;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Notifications;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/SeenNotifications")]
[ApiController]
[Authorize]
public class SeenNotificationController(ISeenNotificationService service) : OdataBaseController
{
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<SeenNotificationViewModel>> Get()
    {
        return await service.GetAll();
    }

    [HttpPut]
    [Route("/odata/SeenNotifications({id:guid})/Seen()")]
    public async Task<IActionResult> Seen([FromRoute] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var checkUpdated = await service.Seen(id);
            if (checkUpdated)
                return Ok();
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
    
    [HttpPut]
    [Route("/odata/SeenNotifications({id:guid})/Process()")]
    public async Task<IActionResult> Process([FromRoute] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var checkUpdated = await service.Process(id);
            if (checkUpdated)
                return Ok();
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
}