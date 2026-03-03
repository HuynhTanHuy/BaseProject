using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.PostViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Menus;
using MDM.BVCR.Services.Menus;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Menus
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Menus")]
    [ApiController]
    [Authorize]
    public class MenuController(IMenuService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<MenuViewModel>> Get()
        {
            return await service.GetAll();
        }
        
        [HttpGet]
        [Route("GetByRole")]
        [EnableQuery]
        public async Task<IQueryable<MenuViewModel>> GetByRole()
        {
            return await service.GetByRole();
        }

    [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostMenuViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Add(model);

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/Menus({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostMenuViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Update(id, model);
                if (checkUpdated)
                    return Ok(model);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpDelete]
        [Route("/odata/Menus({id:guid})")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkDeleted = await service.Delete(id);
                if (checkDeleted)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }
    }
}
