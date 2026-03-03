using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.BiddingPackages;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.MaintenanceUnits;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Services.Lifecycles.MaintenanceHitChecklists
{
    public class MaintenanceHitChecklistService : MDMBaseService, IMaintenanceHitChecklistService
    {
        private readonly IRepository<MaintenanceHitChecklist> _repository;
        private readonly IRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly Guid _currentUserId;

        public MaintenanceHitChecklistService(
            IHttpContextAccessor httpContextAccessor,
            IRepository<ApplicationUser> userRepository,
            IMapper mapper,
            IRepository<MaintenanceHitChecklist> repository,
            IRepository<EquipmentChecklist> equipmentChecklistRepository) : base(httpContextAccessor, userRepository, mapper)
        {
            _currentUserId = GetCurrentUserId();
            _repository = repository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
        }
        public async Task<IQueryable<MaintenanceHitChecklistViewModel>> GetByMaintenanceHitId(Guid id)
        {
            var maintenanceHitChecklist = await Task.Run(() => _repository.QueryableAsNoTracking()
                .Include(x => x.EquipmentChecklist)
                .Where(x => !x.Delete && x.MaintenanceHitId.Equals(id)));

            return maintenanceHitChecklist.ProjectTo<MaintenanceHitChecklistViewModel>(_mapper.ConfigurationProvider);
        }

        public async Task<MaintenanceHitChecklist> Add(PostMaintenanceHitChecklistViewModel model)
        {
            var equipmentChecklist = await _equipmentChecklistRepository.FindAsync(model.EquipmentChecklistId);
            if (equipmentChecklist is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentChecklistId {model.EquipmentChecklistId} trong hệ thống!");

            var newData = _mapper.Map<PostMaintenanceHitChecklistViewModel, MaintenanceHitChecklist>(model);
            await _repository.AddAsync(newData);
            await _repository.SaveNowAsync();
            return newData;
        }
        public async Task<bool> Update(Guid id, PostMaintenanceHitChecklistViewModel model)
        {
            var equipmentChecklist = await _equipmentChecklistRepository.FindAsync(model.EquipmentChecklistId);
            if (equipmentChecklist is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentChecklistId {model.EquipmentChecklistId} trong hệ thống!");

            var maintenanceHitChecklist = await _repository.FindAsync(id);
            if (maintenanceHitChecklist is not { Delete: false }) throw new Exception($"Không tìm thấy MaintenanceHitChecklistId {id} trong hệ thống!");
            maintenanceHitChecklist = _mapper.Map(model, maintenanceHitChecklist);

            maintenanceHitChecklist.UpdateDate = DateTime.Now;
            await _repository.UpdateAsync(maintenanceHitChecklist);
            await _repository.SaveNowAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var maintenanceHitChecklist = await _repository.FindAsync(id);
            if (maintenanceHitChecklist == null) throw new Exception($"Không tìm thấy MaintenanceHitChecklistId {id} trong hệ thống!");
            maintenanceHitChecklist.Delete = true;
            maintenanceHitChecklist.UpdateDate = DateTime.Now;
            await _repository.UpdateAsync(maintenanceHitChecklist);
            await _repository.SaveNowAsync();
            return true;
        }
    }
}
