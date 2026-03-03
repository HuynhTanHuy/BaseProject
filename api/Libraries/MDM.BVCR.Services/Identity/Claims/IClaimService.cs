using MDM.BVCR.Domain.PostViewModels.Identity;
using MDM.BVCR.Domain.ViewModels.Identity;

namespace MDM.BVCR.Services.Identity.Claims
{
    public interface IClaimService
    {
        public Task<IQueryable<ClaimViewModel>> GetAll();
        public Task<bool> AddClaimsInRole(PostClaimViewModel model);
    }
}
