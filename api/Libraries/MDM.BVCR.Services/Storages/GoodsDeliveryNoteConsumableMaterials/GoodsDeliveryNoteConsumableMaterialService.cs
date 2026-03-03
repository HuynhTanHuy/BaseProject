using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNoteConsumableMaterials
{
    public class GoodsDeliveryNoteConsumableMaterialService : IGoodsDeliveryNoteConsumableMaterialService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<GoodsDeliveryNoteConsumableMaterial> _goodsDeliveryNoteConsumableMaterialRepository;

        public GoodsDeliveryNoteConsumableMaterialService(
            IMapper mapper,
            IRepository<GoodsDeliveryNoteConsumableMaterial> goodsDeliveryNoteConsumableMaterialRepository)
        {
            _mapper = mapper;
            _goodsDeliveryNoteConsumableMaterialRepository = goodsDeliveryNoteConsumableMaterialRepository;
        }

        public async Task<IQueryable<GoodsDeliveryNoteConsumableMaterialViewModel>> GetAll()
        {
            var equipments = await Task.Run(() => _goodsDeliveryNoteConsumableMaterialRepository.QueryableAsNoTracking());

            return equipments.ProjectTo<GoodsDeliveryNoteConsumableMaterialViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
