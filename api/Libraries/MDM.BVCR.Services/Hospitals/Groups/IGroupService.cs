using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Services.Hospitals.Groups;

public interface IGroupService
{
    public Task<IQueryable<GroupViewModel>> GetAll();
    public Task<Group> Add(PostGroupViewModel model);
    public Task<bool> Delete(Guid id);
    public Task<bool> Update(Guid id, PostGroupViewModel model);
}
