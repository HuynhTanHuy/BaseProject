using MDM.BVCR.Domain.ViewModels.Suppliers;

namespace MDM.BVCR.Services.Suppliers.Places
{
    public interface IPlaceService
    {
        public Task<List<PlaceViewModel>> GetAll();
        public Task<List<PlaceViewModel>> Grouped();
    }
}
