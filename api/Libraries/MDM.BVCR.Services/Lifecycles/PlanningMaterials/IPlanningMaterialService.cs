using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.PlanningMaterials;

public interface IPlanningMaterialService
{
    public Task<IQueryable<PlanningMaterialViewModel>> GetAll();
    public Task<bool> Settlement(List<SettlementPlanningMaterialViewModel> models);
    public Task<bool> Delete(Guid id);
}