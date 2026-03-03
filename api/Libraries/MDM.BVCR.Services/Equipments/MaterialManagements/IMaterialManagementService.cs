using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.MaterialManagements
{
    public interface IMaterialManagementService
    {
        public Task<IQueryable<MaterialManagementViewModel>> GetAll();
        public Task<MaterialManagement> Add(PostMaterialManagementViewModel model);
    }
}
