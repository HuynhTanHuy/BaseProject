using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNoteMaterials
{
    public class GoodsDeliveryNoteMaterialService : IGoodsDeliveryNoteMaterialService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<GoodsDeliveryNoteMaterial> _goodsDeliveryNoteMaterialRepository;

        public GoodsDeliveryNoteMaterialService(
            IMapper mapper,
            IRepository<GoodsDeliveryNoteMaterial> goodsDeliveryNoteMaterialRepository)
        {
            _mapper = mapper;
            _goodsDeliveryNoteMaterialRepository = goodsDeliveryNoteMaterialRepository;
        }

        public async Task<IQueryable<GoodsDeliveryNoteMaterialViewModel>> GetAll()
        {
            var equipments = await Task.Run(() => _goodsDeliveryNoteMaterialRepository.QueryableAsNoTracking());

            return equipments.ProjectTo<GoodsDeliveryNoteMaterialViewModel>(_mapper.ConfigurationProvider);
        }
    }
}
