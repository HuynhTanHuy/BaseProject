using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Identity;
using MDM.BVCR.Domain.PostViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Identity;
using MDM.BVCR.Services.Identity.Roles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Identity
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [ApiController]
    [Authorize]
    [Route("odata/Roles")]
    public class RoleController(IRoleService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<RoleViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpGet]
        [Route("/odata/Users({userId:guid})/GetRoles()")]
        public async Task<List<string>> GetRolesOfUser([FromRoute] Guid userId)
        {
            return await Task.Run(() => service.GetRolesOfUser(userId));

        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostRoleViewModel model)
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
        [Route("/odata/Roles({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostRoleViewModel model)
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

        [HttpPut]
        [Route("/odata/Users({userId:guid})/UpdateRoles()")]
        public async Task<IActionResult> UpdateUserRole([FromRoute] Guid userId, [FromBody] List<InputRoleViewModel> listRole)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.UpdateUserRole(userId, listRole);
                if (checkUpdated)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPost]
        [Route("/odata/Roles({roleId:guid})/AddMenus()")]
        public async Task<IActionResult> AddMenusInRole([FromRoute] Guid roleId, [FromBody] List<PostMenuRoleViewModel> listMenu)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.AddMenusInRole(roleId, listMenu);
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
}
