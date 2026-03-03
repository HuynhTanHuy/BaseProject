using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Storages.LiquidationEquipments
{
    public class LiquidationEquipmentService : ILiquidationEquipmentService
    {
        private readonly IMapper _mapper;
        private readonly IRepository<LiquidationEquipment> _liquidationEquipmentRepository;

        public LiquidationEquipmentService(
            IMapper mapper,
            IRepository<LiquidationEquipment> liquidationEquipmentRepository)
        {
            _mapper = mapper;
            _liquidationEquipmentRepository = liquidationEquipmentRepository;
        }

        public async Task<IQueryable<LiquidationEquipmentViewModel>> GetAll()
        {
            var equipments = await Task.Run(() => _liquidationEquipmentRepository.QueryableAsNoTracking());

            return equipments.ProjectTo<LiquidationEquipmentViewModel>(_mapper.ConfigurationProvider);
        }


    }
}
