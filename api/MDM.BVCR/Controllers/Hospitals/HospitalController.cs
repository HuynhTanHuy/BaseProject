using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Services.Hospitals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Hospitals
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Hospitals")]
    [ApiController]
    public class HospitalController(IHospitalService service) : OdataBaseController
    {
        /// <summary>
        /// Get All Hospitals
        /// </summary>
        [HttpGet, AllowAnonymous]
        [EnableQuery]
        [ResponseCache(VaryByHeader = "User-Agent", Duration = 2592000)]
        //kh cần Authorize vì gọi ở trang Login
        public async Task<IQueryable<HospitalViewModel>> Get() => await service.GetAll();

        /// <summary>
        /// Get Hospital By Id. URL: /odata/Hospitals(f6242438-843a-49b8-a114-adba007ae42f)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [EnableQuery]
        [Route("/odata/Hospitals({id:guid})")]
        public async Task<IActionResult> Get([FromRoute] Guid id)
        {
            var result = await Task.Run(() => service.GetById(id));
            return Ok(result);
        }

        /// <summary>
        /// Add new hospital
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostHospitalViewModel model)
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

        /// <summary>
        /// Edit hospital by Id
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("/odata/Hospitals({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostHospitalViewModel model)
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

        /// <summary>
        /// Delete hospital by Id
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("/odata/Hospitals({id:guid})")]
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
