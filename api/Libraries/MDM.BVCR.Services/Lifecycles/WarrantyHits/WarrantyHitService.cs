using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.InspectionHits;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Lifecycles.WarrantyHits
{
    public class WarrantyHitService: MDMBaseService, IWarrantyHitService
    {
        private readonly IRepository<WarrantyHit> _repository;
        private readonly Guid _currentUserId;
        private readonly IRepository<WarrantyUnit> _warrantyUnitRepository;
        private readonly IRepository<Equipment> _equipmentRepository;
        public WarrantyHitService(
            IHttpContextAccessor httpContextAccessor,
            IRepository<ApplicationUser> userRepository,
            IMapper mapper,
            IRepository<WarrantyHit> repository,
            IRepository<WarrantyUnit> warrantyUnitRepository,
            IRepository<Equipment> equipmentRepository) : base(httpContextAccessor, userRepository, mapper)
        {
            _equipmentRepository = equipmentRepository;
            _warrantyUnitRepository = warrantyUnitRepository;
            _repository = repository;
            _currentUserId = GetCurrentUserId();
        }
        public async Task<IQueryable<WarrantyHitViewModel>> GetAll()
        {
            var warrantyHits = await Task.Run(() => _repository.QueryableAsNoTracking()
                .Include(x => x.Equipment)
                .Include(x => x.WarrantyUnit.CurrentUnit)
                .Include(x => x.SupervisingEngineer)
                .Include(x => x.DepartmentStaff)
                .Where(x => !x.Delete));

            return warrantyHits.ProjectTo<WarrantyHitViewModel>(_mapper.ConfigurationProvider);
        }

        public async Task<WarrantyHit> Add(PostWarrantyHitViewModel model)
        {
            var warrantyUnit = await _warrantyUnitRepository.FindAsync(model.WarrantyUnitId);
            if (warrantyUnit is not { Delete: false }) throw new Exception($"Không tìm thấy WarrantyUnitId {model.WarrantyUnitId} trong hệ thống!");

            var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
            if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

            var newData = _mapper.Map<PostWarrantyHitViewModel, WarrantyHit>(model);

            await _repository.AddAsync(newData);
            await _repository.SaveNowAsync();
            return newData;
        }

        public async Task<bool> Update(Guid id, PostWarrantyHitViewModel model)
        {
            var warrantyHit = await _repository.FindAsync(id);
            if (warrantyHit is not { Delete: false }) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");

            var warrantyUnit = await _warrantyUnitRepository.FindAsync(model.WarrantyUnitId);
            if (warrantyUnit is not { Delete: false }) throw new Exception($"Không tìm thấy WarrantyUnitId {model.WarrantyUnitId} trong hệ thống!");

            var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
            if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");


            warrantyHit = _mapper.Map(model, warrantyHit);

            warrantyHit.UpdateDate = DateTime.Now;
            await _repository.UpdateAsync(warrantyHit);
            await _repository.SaveNowAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var warrantyHit = await _repository.FindAsync(id);
            if (warrantyHit == null) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");
            warrantyHit.Delete = true;
            warrantyHit.UpdateDate = DateTime.Now;
            await _repository.UpdateAsync(warrantyHit);
            await _repository.SaveNowAsync();
            return true;
        }
    }
}
