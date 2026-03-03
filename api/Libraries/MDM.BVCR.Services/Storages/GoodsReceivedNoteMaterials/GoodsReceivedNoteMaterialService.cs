using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteMaterials
{
    public class GoodsReceivedNoteMaterialService : IGoodsReceivedNoteMaterialService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<GoodsReceivedNoteMaterial> _goodsReceivedNoteMaterialRepository;

        public GoodsReceivedNoteMaterialService(
            IMapper mapper,
            IRepository<GoodsReceivedNoteMaterial> goodsReceivedNoteMaterialRepository)
        {
            _mapper = mapper;
            _goodsReceivedNoteMaterialRepository = goodsReceivedNoteMaterialRepository;
        }

        public async Task<IQueryable<GoodsReceivedNoteMaterialViewModel>> GetAll()
        {
            var equipments = await Task.Run(() => _goodsReceivedNoteMaterialRepository.QueryableAsNoTracking());

            return equipments.ProjectTo<GoodsReceivedNoteMaterialViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
