using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNoteEquipments
{
    public class GoodsDeliveryNoteEquipmentService : IGoodsDeliveryNoteEquipmentService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<GoodsDeliveryNoteEquipment> _goodsDeliveryNoteEquipmentRepository;

        public GoodsDeliveryNoteEquipmentService(
            IMapper mapper,
            IRepository<GoodsDeliveryNoteEquipment> goodsDeliveryNoteEquipmentRepository)
        {
            _mapper = mapper;
            _goodsDeliveryNoteEquipmentRepository = goodsDeliveryNoteEquipmentRepository;
        }

        public async Task<IQueryable<GoodsDeliveryNoteEquipmentViewModel>> GetAll()
        {
            var equipments = await Task.Run(() => _goodsDeliveryNoteEquipmentRepository.QueryableAsNoTracking());

            return equipments.ProjectTo<GoodsDeliveryNoteEquipmentViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
