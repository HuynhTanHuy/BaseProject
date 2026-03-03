using AutoMapper;
using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Dto.EmailService;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Equipments;
using MDM.BVCR.Services.Lifecycles;
using MDM.BVCR.Services.Storages.InventoryEquipmentStatuses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;

namespace MDM.BVCR.Controllers.Equipments;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/Equipments")]
[ApiController]
[Authorize]
public class EquipmentController(
    IMapper mapper,
    IEquipmentService service,
    ILifecycleService lifecycleService,
     IDataUpdateService dataUpdateService,
IInventoryEquipmentStatusService inventoryEquipmentStatusService) : OdataBaseController
{

    //[HttpGet]
    //[EnableQuery]
    //public async Task<IQueryable<EquipmentViewModel>> Get()
    //{
    //    return await service.GetAll();
    //}


    [HttpGet]
    [EnableQuery]
    public ActionResult<IQueryable<EquipmentViewModel>> GetSummary()
    {
        var query = service.GetSummary();
        return Ok(query);
    }

    [HttpGet]
    [Route("/odata/Equipments({id:guid})/GetQR()")]
    public async Task<IActionResult> GetQR(Guid id)
    {
        var equipmentQR = await service.GetQR(id);
        return File(equipmentQR.BitMap, "application/octet-stream", equipmentQR.Code + ".png");
    }

    [HttpGet]
    [EnableQuery]
    [Route("/odata/Equipments({id:guid})/GetLifecycles()")]
    public async Task<IQueryable<LifecycleViewModel>> GetLifecycles([FromRoute] Guid id)
    {
        var data = await lifecycleService.GetAll(id);
        return data;
    }

    [HttpGet]
    [EnableQuery]
    [Route("/odata/Equipments({id:guid})/GetAllInfo()")]
    public async Task<AllInfoViewModel> GetAllInfo([FromRoute] Guid id)
    {
        var data = await service.GetAllInfo(id);
        return data;
    }

    [HttpGet]
    [EnableQuery]
    [Route("/odata/Equipments({id:guid})/GetInventories()")]
    public async Task<IQueryable<InventoryEquipmentStatusViewModel>> GetInventories([FromRoute] Guid id)
    {
        var data = await inventoryEquipmentStatusService.GetAll(id);
        return data;
    }

    [HttpGet]
    [EnableQuery]
    [Route("/odata/Equipments({id:guid})/GetFiles()")]
    public async Task<EquipmentFilesViewModel> GetFiles([FromRoute] Guid id)
    {
        var data = await service.GetFiles(id);
        return data;
    }

    [HttpPost]
    [Route("/odata/Equipments({id:guid})/AddFile()")]
    public async Task<IActionResult> AddFile([FromRoute] Guid id, [FromForm] PostUploadFilesViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.AddFile(id, model);
            if (resultObject != null)
            {
                return Ok(new { message = "Update successful", data = resultObject });
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostEquipmentViewModel model)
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
                await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "create", resultObject);
                return Ok(new { message = "Create successful", data = resultObject });
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
    [HttpPut]
    [Route("/odata/Equipments({id:guid})/UpdateMainImage()")]
    public async Task<IActionResult> UpdateMainImage([FromRoute] Guid id, [FromBody] string image)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkUpdated = await service.UpdateMainImage(id, image);
            if (checkUpdated)
            {
                await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "update", new { Id = id, Model = image });

                return Ok(image);
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
    [HttpPut]
    [Route("/odata/Equipments({id:guid})")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostEquipmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.Update(id, model);
            if (resultObject != null)
            {
                await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "update", new { Id = id, Model = resultObject });

                return Ok(resultObject);
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpDelete]
    [Route("/odata/Equipments({id:guid})")]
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
                await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "delete", new { Id = id });

                return Ok();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
    [HttpDelete]
    [Route("/odata/Equipments({equipmentId:guid})/DeleteFiles")]
    public async Task<IActionResult> DeleteFiles([FromRoute] Guid equipmentId, [FromBody] List<Guid> fileIds)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkDeleted = await service.DeleteFiles(equipmentId, fileIds);
            if (checkDeleted)
                return Ok(true);
            return NotFound();
        }
        catch (Exception ex)
        {

            return ErrosResponse(ex.Message);
        }
    }
    [HttpPost]
    [Route("/odata/Equipments/AddMultiple")]
    public async Task<IActionResult> AddMultiple([FromBody] List<PostEquipmentViewModel> models)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var results = await service.AddMultiple(models);
            if (results != null)
            {
                await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "createMultiple", results);
                return Ok(new { message = "Create multiple successful", data = results });
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
}