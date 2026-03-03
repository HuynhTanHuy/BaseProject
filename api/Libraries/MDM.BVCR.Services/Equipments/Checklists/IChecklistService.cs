using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.Checklists;

public interface IChecklistService
{
    public Task<IQueryable<ChecklistViewModel>> GetAll();
    public Task<Checklist> Add(PostChecklistViewModel model);
    public Task<bool> Update(Guid id, PostChecklistViewModel model);
    public Task<bool> Delete(Guid id);
}
