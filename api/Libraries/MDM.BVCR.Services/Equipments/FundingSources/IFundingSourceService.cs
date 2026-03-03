using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.FundingSources;

public interface IFundingSourceService
{
    public Task<IQueryable<FundingSourceViewModel>> GetAll();
    public Task<FundingSource> Add(PostFundingSourceViewModel model);
    public Task<bool> Update(Guid id, PostFundingSourceViewModel model);
    public Task<bool> Delete(Guid id);
}
