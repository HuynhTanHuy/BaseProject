using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Files;

namespace MDM.BVCR.Services.Files
{
    public interface IUploadFileService
    {
        public Task<IQueryable<UploadFileViewModel>> GetAllForEquipment(Guid id);
        public Task<IQueryable<UploadFileViewModel>> GetAllForRepairRequest(Guid id);
        public Task<IQueryable<UploadFileViewModel>> GetAllForLiquidation(Guid id);
        public Task<UploadFileViewModel> Get(Guid id);
        public Task<UploadFile> Add(PostUploadFileViewModel model);
        public Task<List<UploadFile>> AddMultiple(PostUploadFilesViewModel model, Guid equipmentId);
        public Task<bool> Update(Guid id, PostUploadFileViewModel model);
        public Task<bool> Delete(Guid id);
        public Task<bool> DeleteMultiple(List<Guid> ids);
    }
}
