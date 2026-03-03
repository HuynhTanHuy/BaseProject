using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.BiddingPackages.BiddingPackageDetails
{
    public interface IBiddingPackageDetailService
    {
        public Task<IQueryable<BiddingPackageDetailViewModel>> GetAll();
        public Task<IQueryable<BiddingPackageDetailViewModel>> GetByBiddingPackageId(Guid biddingPackageId);
    }
}
