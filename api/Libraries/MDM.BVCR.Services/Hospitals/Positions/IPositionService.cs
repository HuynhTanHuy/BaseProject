using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Services.Hospitals.Positions
{
    public interface IPositionService
    {
        public Task<IQueryable<PositionViewModel>> GetAll();
        public Task<Position> Add(PostPositionViewModel model);
        public Task<bool> Delete(Guid id);
        public Task<bool> Update(Guid id, PostPositionViewModel model);
    }
}
