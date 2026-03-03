using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages
{
    public interface IStorageService
    {
        Task<IQueryable<StorageViewModel>> GetAll();
    }
}
