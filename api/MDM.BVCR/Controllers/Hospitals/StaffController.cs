using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Hospitals.Positions;
using MDM.BVCR.Services.Hospitals.Staffs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Hospitals;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/Staffs")]
[ApiController]
[Authorize]
public class StaffController(IStaffService service, IDataUpdateService dataUpdateService) : OdataBaseController
{

    /// <summary>
    /// Get all staffs of hospital
    /// </summary>
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<StaffViewModel>> Get()
    {
        return await service.GetAll();
    }

    /// <summary>
    /// Add new staff of hospital
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostStaffViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.Add(model);

            if (resultObject != null)
            {
                await dataUpdateService.BroadcastDataChangedAsync("lstStaffs", "create", resultObject);
            }

            return Created("Success", resultObject);
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpPut]
    [Route("/odata/Staffs({id:guid})")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostStaffViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var checkUpdated = await service.Update(id, model);
            if (checkUpdated)
            {
                await dataUpdateService.BroadcastDataChangedAsync("lstStaffs", "update", new { Id = id, Model = model });

                return Ok(model);
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }

    }

    [HttpPut]
    [Route("/odata/Staffs({id:guid})/UpdateInfo()")]
    public async Task<IActionResult> Put([FromRoute] Guid id, UpdateStaffInfoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var resultObject = await service.UpdateInfo(id, model);
            if (resultObject != null)
            {
                //   await dataUpdateService.BroadcastDataChangedAsync("lstStaffs", "update", new { Id = id, Model = resultObject });
                return Ok(resultObject);
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }

    }

    [HttpPut]
    [Route("/odata/Staffs({id:guid})/LinkUser()")]
    public async Task<IActionResult> LinkUser([FromRoute] Guid id, [FromBody] Guid userId)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var result = await service.LinkUser(id, userId);
            if (result)
                return Ok(new { message = "Liên kết tài khoản thành công" });

            return NotFound(new { message = "Không tìm thấy nhân viên hoặc tài khoản" });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }


    [HttpDelete]
    [Route("/odata/Staffs({id:guid})")]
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
            {
                await dataUpdateService.BroadcastDataChangedAsync("lstStaffs", "delete", new { Id = id });

                return Ok();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
}