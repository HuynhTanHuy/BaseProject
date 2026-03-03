using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Services.Identity.Claims;
using Microsoft.AspNetCore.OData.Query;
using MDM.BVCR.Domain.ViewModels.Identity;
using MDM.BVCR.Domain.PostViewModels.Identity;

namespace MDM.BVCR.Controllers.Identity;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/RoleClaims")]
[ApiController]
[Authorize]
public class RoleClaimController(IClaimService service) : OdataBaseController
{
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<ClaimViewModel>> Get()
    {
        return await service.GetAll();
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostClaimViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.AddClaimsInRole(model);
            return Created("Success", resultObject);
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
}