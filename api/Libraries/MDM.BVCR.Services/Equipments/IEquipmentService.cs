using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Equipments;

public interface IEquipmentService
{
    public Task<IQueryable<EquipmentViewModel>> GetAll();
    public IQueryable<EquipmentViewModel> GetSummary();
    public Task<EquipmentFilesViewModel> GetFiles(Guid id);
    public Task<AllInfoViewModel> GetAllInfo(Guid id);
    public Task<EquipmentQRViewModel> GetQR(Guid id);
    public Task<bool> UpdateMainImage(Guid id, string image);
    public Task<List<UploadFile>> AddFile(Guid id, PostUploadFilesViewModel model);
    public Task<bool> DeleteFiles(Guid equipmentId, List<Guid> fileIds);
    public Task<EquipmentViewModel> Add(PostEquipmentViewModel model);
    public Task<EquipmentViewModel> Update(Guid id, PostEquipmentViewModel model);
    public Task<bool> Delete(Guid id);
    public Task<List<EquipmentViewModel>> AddMultiple(List<PostEquipmentViewModel> models);

}