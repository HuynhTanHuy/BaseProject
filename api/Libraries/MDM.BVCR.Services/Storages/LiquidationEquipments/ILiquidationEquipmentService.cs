using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.LiquidationEquipments
{
    public interface ILiquidationEquipmentService
    {
        public Task<IQueryable<LiquidationEquipmentViewModel>> GetAll();
    }
}
