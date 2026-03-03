using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts.Acceptances;
using MDM.BVCR.Domain.ViewModels.Contracts.Acceptances;

namespace MDM.BVCR.Services.Contracts.Acceptances
{
    public interface IAcceptanceDetailService
    {
        public Task<IQueryable<AcceptanceDetailViewModel>> GetAll();
        public Task<AcceptanceDetail> Add(PostAcceptanceDetailViewModel model);
        public Task<bool> Update(Guid id, PostAcceptanceDetailViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
