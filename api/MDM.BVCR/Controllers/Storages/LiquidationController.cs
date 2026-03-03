using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.Liquidations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Liquidations")]
    [ApiController]
    [Authorize]
    public class LiquidationController(ILiquidationService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<LiquidationViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostLiquidationViewModel model)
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

        //[HttpPost]
        //[Route("/odata/Liquidations({id:guid})")]
        //public async Task<IActionResult> Post([FromRoute] Guid id, [FromBody] List<Guid> fileIds)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    try
        //    {
        //        var checkUpdated = await service.AddFiles(id, fileIds);
        //        if (checkUpdated)
        //            return Ok();
        //        return NotFound();
        //    }
        //    catch (Exception ex)
        //    {
        //        return ErrosResponse(ex.Message);
        //    }
        //}
        [HttpPost]
        [Route("/odata/Liquidations({id:guid})/Files")]
        public async Task<IActionResult> Post([FromRoute] Guid id, [FromBody] PostLiquidationFileViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await service.AddFiles(id, model);
                if (!result)
                    return NotFound();

                return Ok();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        


        [HttpPut]
        [Route("/odata/Liquidations({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostLiquidationViewModel model)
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
        [Route("/odata/Liquidations({id:guid})/UpdateStatus()")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] UpdateStatusLiquidationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.UpdateStatus(id, model);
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
        [Route("/odata/Liquidations({id:guid})/Liquidate()")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] List<PostLiquidationEquipmentViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Liquidate(id, models);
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
        [Route("/odata/Liquidations({id:guid})/HandOver()")]
        public async Task<IActionResult> Put([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.HandOver(id);
                if (checkUpdated)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpDelete]
        [Route("/odata/Liquidations({id:guid})")]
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
