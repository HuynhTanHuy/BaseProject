using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.LendingUnits;

public interface ILendingUnitService
{
    public Task<IQueryable<LendingUnitViewModel>> GetAll();
    public Task<LendingUnit> Add(PostLendingUnitViewModel model);
    public Task<bool> Update(Guid id, PostLendingUnitViewModel model);
    public Task<bool> Delete(Guid id);
}