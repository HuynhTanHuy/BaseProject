using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.PlanningMaterials;

public class PlanningMaterialService(
    IMapper mapper,
    IRepository<PlanningMaterial> repository)
    : IPlanningMaterialService
{
    public async Task<IQueryable<PlanningMaterialViewModel>> GetAll()
    {
        var planningMaterials = await Task.Run(() => repository.QueryableAsNoTracking()
            .Where(x => !x.Delete));

        return planningMaterials.ProjectTo<PlanningMaterialViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<bool> Settlement(List<SettlementPlanningMaterialViewModel> models)
    {
        foreach (var model in models) 
        {
            var planningMaterial = await repository.FindAsync(model.Id);
            if (planningMaterial == null || planningMaterial.Delete)
            {
                throw new Exception("Dự trù vật tư không tồn tại trong hệ thống");
            }

            planningMaterial = mapper.Map(model, planningMaterial);
            await repository.UpdateAsync(planningMaterial);
            await repository.SaveNowAsync();
        }

        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var planningMaterial = await repository.FindAsync(id);
        if (planningMaterial == null || planningMaterial.IsDelivered) return false;
        planningMaterial.Delete = true;
        planningMaterial.UpdateDate = DateTime.Now;

        await repository.UpdateAsync(planningMaterial);
        await repository.SaveNowAsync();
        return true;

    }
}