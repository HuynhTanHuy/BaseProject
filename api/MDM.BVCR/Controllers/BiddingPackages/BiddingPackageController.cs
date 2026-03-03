using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.BiddingPackages;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using MDM.BVCR.Services.BiddingPackages;
using MDM.BVCR.Services.DataUpdate;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.BiddingPackages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/BiddingPackages")]
    [ApiController]
    [Authorize]
    public class BiddingPackageController(IBiddingPackageService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        /// <summary>
        /// Get All BiddingPackages
        /// </summary>
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<BiddingPackageViewModel>> Get()
        {
            return await service.GetAll();
        }

        /// <summary>
        /// Get BiddingPackage By Id. URL: /odata/BiddingPackages(f6242438-843a-49b8-a114-adba007ae42f)
        /// </summary>
        [HttpGet]
        [EnableQuery]
        [Route("/odata/BiddingPackages({id:guid})")]
        public async Task<IActionResult> Get([FromRoute] Guid id)
        {
            try
            {
                var biddingPackage = await service.GetById(id);
                if (biddingPackage != null)
                {
                    return Ok(biddingPackage);
                }

                return NotFound(new { message = "BiddingPackage not found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        /// <summary>
        /// Add new BiddingPackage
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostBiddingPackageViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstBiddingPackages", "create", resultObject);
                    return Created("Success", new { message = "Create successful", data = resultObject });
                }
                return BadRequest(new { message = "Failed to create BiddingPackage." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        /// <summary>
        /// Update BiddingPackage
        /// </summary>
        [HttpPut]
        [Route("/odata/BiddingPackages({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostBiddingPackageViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstBiddingPackages", "update", new { Id = id, Model = resultObject });
                    return Ok(new { message = "Update successful", data = resultObject });
                }
                return NotFound(new { message = "BiddingPackage not found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        /// <summary>
        /// Delete BiddingPackage
        /// </summary>
        [HttpDelete]
        [Route("/odata/BiddingPackages({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstBiddingPackages", "delete", new { Id = id });
                    return Ok(new { message = "Delete successful" });
                }
                return NotFound(new { message = "BiddingPackage not found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }
    }
}
