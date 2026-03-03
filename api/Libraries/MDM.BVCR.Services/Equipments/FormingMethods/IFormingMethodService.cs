using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.FormingMethods;

public interface IFormingMethodService
{
    public Task<IQueryable<FormingMethodViewModel>> GetAll();
    public Task<FormingMethod> Add(PostFormingMethodViewModel model);
    public Task<bool> Update(Guid id, PostFormingMethodViewModel model);
    public Task<bool> Delete(Guid id);
}
