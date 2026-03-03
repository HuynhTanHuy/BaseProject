using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteConsumableMaterials
{
    public class GoodsReceivedNoteConsumableMaterialService : IGoodsReceivedNoteConsumableMaterialService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<GoodsReceivedNoteConsumableMaterial> _goodsReceivedNoteConsumableMaterialRepository;

        public GoodsReceivedNoteConsumableMaterialService(
            IMapper mapper,
            IRepository<GoodsReceivedNoteConsumableMaterial> goodsReceivedNoteConsumableMaterialRepository)
        {
            _mapper = mapper;
            _goodsReceivedNoteConsumableMaterialRepository = goodsReceivedNoteConsumableMaterialRepository;
        }

        public async Task<IQueryable<GoodsReceivedNoteConsumableMaterialViewModel>> GetAll()
        {
            var equipments = await Task.Run(() => _goodsReceivedNoteConsumableMaterialRepository.QueryableAsNoTracking());

            return equipments.ProjectTo<GoodsReceivedNoteConsumableMaterialViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
