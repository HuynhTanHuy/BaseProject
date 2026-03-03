using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.UsageLayouts;

public interface IUsageLayoutService
{
    public Task<IQueryable<UsageLayoutViewModel>> GetAll();
    public Task<UsageLayout> Add(PostUsageLayoutViewModel model);
    public Task<bool> Update(Guid id, PostUsageLayoutViewModel model);
    public Task<bool> Delete(Guid id);
}
