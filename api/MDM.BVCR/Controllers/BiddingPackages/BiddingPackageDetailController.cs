using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using MDM.BVCR.Services.BiddingPackages;
using MDM.BVCR.Services.BiddingPackages.BiddingPackageDetails;
using MDM.BVCR.Services.DataUpdate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.BiddingPackages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/BiddingPackageDetails")]
    [ApiController]
    [Authorize]
    public class BiddingPackageDetailController(IBiddingPackageDetailService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<BiddingPackageDetailViewModel>> Get()
        {
            return await service.GetAll();
        }

        /// <summary>
        /// Get BiddingPackageDetails by BiddingPackageId
        /// URL: /odata/BiddingPackageDetail({biddingPackageId})
        /// </summary>
        [HttpGet]
        [EnableQuery]
        [Route("/odata/BiddingPackageDetail({biddingPackageId:guid})")]
        public async Task<IQueryable<BiddingPackageDetailViewModel>> GetByBiddingPackageId([FromRoute] Guid biddingPackageId)
        {
            return await service.GetByBiddingPackageId(biddingPackageId);
        }
    }
}
