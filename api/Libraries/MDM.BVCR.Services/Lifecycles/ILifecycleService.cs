using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles;

public interface ILifecycleService
{
    Task<IQueryable<LifecycleViewModel>> GetAll(Guid id);
    Task<IQueryable<RepairGeneralViewModel>> GetRepair(Guid id);
    RepairButton GetVisibleRepairButtons(string[] currentRoles,
        RepairRequestStatus status, RepairRequestReview? review, RepairPlanningStatus? repairPlanningStatus, RepairPlannningSolution? repairPlannningSolution);
}