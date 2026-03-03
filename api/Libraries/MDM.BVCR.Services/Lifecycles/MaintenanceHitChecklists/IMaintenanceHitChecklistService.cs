using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Lifecycles.MaintenanceHitChecklists
{
    public interface IMaintenanceHitChecklistService
    {
        public Task<IQueryable<MaintenanceHitChecklistViewModel>> GetByMaintenanceHitId(Guid id);
        public Task<MaintenanceHitChecklist> Add(PostMaintenanceHitChecklistViewModel model);
        public Task<bool> Update(Guid id, PostMaintenanceHitChecklistViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
