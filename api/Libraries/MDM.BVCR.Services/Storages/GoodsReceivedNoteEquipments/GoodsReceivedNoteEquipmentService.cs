using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteEquipments
{
    public class GoodsReceivedNoteEquipmentService : IGoodsReceivedNoteEquipmentService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<GoodsReceivedNoteEquipment> _goodsReceivedNoteEquipmentRepository;

        public GoodsReceivedNoteEquipmentService(
            IMapper mapper, 
            IRepository<GoodsReceivedNoteEquipment> goodsReceivedNoteEquipmentRepository)
        {
            _mapper = mapper;
            _goodsReceivedNoteEquipmentRepository = goodsReceivedNoteEquipmentRepository;
        }

        public async Task<IQueryable<GoodsReceivedNoteEquipmentViewModel>> GetAll()
        {
            var equipments = await Task.Run(() => _goodsReceivedNoteEquipmentRepository.QueryableAsNoTracking());
            
            return equipments.ProjectTo<GoodsReceivedNoteEquipmentViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
