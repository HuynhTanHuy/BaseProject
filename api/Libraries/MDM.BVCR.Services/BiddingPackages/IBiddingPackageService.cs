using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Domain.PostViewModels.BiddingPackages;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.BiddingPackages
{
    public interface IBiddingPackageService
    {
        public Task<IQueryable<BiddingPackageViewModel>> GetAll();
        public Task<BiddingPackageViewModel?> GetById(Guid id);
        public Task<BiddingPackageViewModel> Add(PostBiddingPackageViewModel model);
        public Task<BiddingPackageViewModel> Update(Guid id, PostBiddingPackageViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
