using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts.Acceptances;
using MDM.BVCR.Domain.ViewModels.Contracts.Acceptances;

namespace MDM.BVCR.Services.Contracts.Acceptances
{
    public interface IAcceptanceService
    {
        public Task<IQueryable<AcceptanceViewModel>> GetAll();
        public Task<Acceptance> Add(PostAcceptanceViewModel model);
        public Task<bool> Update(Guid id, PostAcceptanceViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
