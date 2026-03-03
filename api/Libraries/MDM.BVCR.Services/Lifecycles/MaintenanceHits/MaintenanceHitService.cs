using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Lifecycles.MaintenanceHits;

public class MaintenanceHitService : MDMBaseService, IMaintenanceHitService
{
    private readonly IRepository<MaintenanceHit> _repository;
    private readonly IRepository<MaintenanceUnit> _maintenanceUnitRepository;
    private readonly IRepository<Core.Models.Hospitals.Staff> _staffRepository;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IRepository<MaintenanceHitChecklist> _maintenanceHitChecklistRepository;
    private readonly IRepository<EquipmentChecklist> _equipmentChecklistRepository;
    private readonly Guid _currentUserId;

    public MaintenanceHitService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<MaintenanceHit> repository,
        IRepository<MaintenanceUnit> maintenanceUnitRepository,
        IRepository<Equipment> equipmentRepository,
        IRepository<Core.Models.Hospitals.Staff> staffRepository,
        IRepository<MaintenanceHitChecklist> maintenanceHitChecklistRepository,
        IRepository<EquipmentChecklist> equipmentChecklistRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _equipmentRepository = equipmentRepository;
        _maintenanceUnitRepository = maintenanceUnitRepository;
        _maintenanceHitChecklistRepository = maintenanceHitChecklistRepository;
        _equipmentChecklistRepository = equipmentChecklistRepository;
        _staffRepository = staffRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<MaintenanceHitViewModel>> GetAll()
    {
        var maintenanceHits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment).ThenInclude(y => y.Managements).ThenInclude(z => z.Department)
            .Include(x => x.MaintenanceUnit.CurrentUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete));

        return maintenanceHits.ProjectTo<MaintenanceHitViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<MaintenanceHit> Add(PostMaintenanceHitViewModel model)
    {
        if (model.MaintenanceUnitId != null)
        {
            var maintenanceUnit = await _maintenanceUnitRepository.FindAsync(model.MaintenanceUnitId);
            if (maintenanceUnit is not { Delete: false })
                throw new Exception($"Không tìm thấy MaintenanceUnitId {model.MaintenanceUnitId} trong hệ thống!");
        }

        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false })
            throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        if (model.SupervisingEngineerId != null)
        {
            var supervisingEngineer = await _staffRepository.FindAsync(model.SupervisingEngineerId);
            if (supervisingEngineer is not { Delete: false })
                throw new Exception($"Không tìm thấy SupervisingEngineerId {model.SupervisingEngineerId} trong hệ thống!");
        }

        if (model.DepartmentStaffId != null)
        {
            var departmentStaff = await _staffRepository.FindAsync(model.DepartmentStaffId);
            if (departmentStaff is not { Delete: false })
                throw new Exception($"Không tìm thấy DepartmentStaffId {model.DepartmentStaffId} trong hệ thống!");
        }

        var newData = _mapper.Map<PostMaintenanceHitViewModel, MaintenanceHit>(model);

        newData.CreatorId = _currentUserId;

        if (newData.Checklists != null)
        {
            foreach (var checklist in newData.Checklists)
            {

                var equipmentChecklist = await _equipmentChecklistRepository.FindAsync(checklist.EquipmentChecklistId);
                if (equipmentChecklist is not { Delete: false })
                    throw new Exception($"Không tìm thấy EquipmentChecklistId {checklist.EquipmentChecklistId} trong hệ thống!");
                checklist.MaintenanceHit = newData;
            }
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }


    public async Task<bool> Update(Guid id, PostMaintenanceHitViewModel model)
    {
        var maintenanceHit = await _repository.FindAsync(id);
        if (maintenanceHit == null || maintenanceHit.Delete ||
            maintenanceHit.Progress == ImplementationProgress.Complete)
            throw new Exception($"Lượt thực hiện ở trạng thái {maintenanceHit.Progress.GetDescription()}, không thể sửa!");

        var maintenanceUnit = await _maintenanceUnitRepository.FindAsync(model.MaintenanceUnitId);
        if (model.MaintenanceUnitId != null && maintenanceUnit is not { Delete: false })
            throw new Exception($"Không tìm thấy MaintenanceUnitId {model.MaintenanceUnitId} trong hệ thống!");

        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false })
            throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        // Update MaintenanceHit
        maintenanceHit.EquipmentId = model.EquipmentId;
        maintenanceHit.MaintenanceUnitId = model.MaintenanceUnitId;
        maintenanceHit.SupervisingEngineerId = model.SupervisingEngineerId;
        maintenanceHit.Note = model.Note;
        maintenanceHit.StartDate = model.StartDate ?? DateTime.Now;
        maintenanceHit.CompleteDate = model.CompleteDate;
        maintenanceHit.UpdateDate = DateTime.Now;
        maintenanceHit.UpdatorId = _currentUserId;

        /// Load tracked
        var maintenanceHitChecklists = await _maintenanceHitChecklistRepository.Queryable()
            .Where(x => x.MaintenanceHitId == id)
            .ToListAsync();

        foreach (var maintenanceHitChecklist in maintenanceHitChecklists)
        {

            var item = model.Checklists.FirstOrDefault(x => x.EquipmentChecklistId == maintenanceHitChecklist.EquipmentChecklistId);
            if (item == null)
            {
                throw new Exception($"Không tìm thấy EquipmentChecklistId trong hệ thống!");
            }
            _mapper.Map(item, maintenanceHitChecklist);
        }

        await _maintenanceHitChecklistRepository.SaveNowAsync();
        await _repository.SaveNowAsync();

        return true;
    }


    public async Task<bool> Delete(Guid id)
    {
        var maintenanceHit = await _repository.FindAsync(id);
        if (maintenanceHit is not { Progress: ImplementationProgress.Processing })
            throw new Exception($"Lượt thực hiện ở trạng thái {maintenanceHit.Progress.GetDescription()}, không thể xóa!");
        maintenanceHit.Delete = true;
        maintenanceHit.DeleteDate = DateTime.Now;
        maintenanceHit.DeletorId = _currentUserId;

        await _repository.UpdateAsync(maintenanceHit);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Complete(Guid id, CompleteMaintenanceHitViewModel model)
    {
        var maintenanceHit = await _repository.FindAsync(id);
        if (maintenanceHit == null || maintenanceHit.Delete ||
            maintenanceHit.Progress == ImplementationProgress.Complete)
            throw new Exception($"Lượt thực hiện ở trạng thái {maintenanceHit.Progress.GetDescription()}, không thể sửa!");
        maintenanceHit.Progress = ImplementationProgress.Complete;
        maintenanceHit.CompleteDate = model.CompleteDate;
        maintenanceHit.EngineerConfirmationDate = model.EngineerConfirmationDate;
        maintenanceHit.Note = maintenanceHit.Note + " " + model.Note;
        maintenanceHit.UpdateDate = DateTime.Now;
        maintenanceHit.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(maintenanceHit);
        await _repository.SaveNowAsync();
        return true;

    }

    public async Task<bool> DepartmentConfirm(Guid id, DepartmentConfirmMaintenanceHitViewModel model)
    {
        var maintenanceHit = await _repository.FindAsync(id);
        if (maintenanceHit == null || maintenanceHit.Delete)
            throw new Exception("Lượt bảo trì không tồn tại trong hệ thống!");
        maintenanceHit.DepartmentStaffId = model.DepartmentStaffId;
        maintenanceHit.DepartmentConfirmationDate = model.DepartmentConfirmationDate;
        maintenanceHit.Quality = (Quality)model.Quality;
        maintenanceHit.Note = maintenanceHit.Note + " " + model.Note;
        maintenanceHit.UpdateDate = DateTime.Now;
        maintenanceHit.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(maintenanceHit);
        await _repository.SaveNowAsync();
        return true;

    }

    public async Task<List<MaintenanceHitChecklistViewModel>> Check(Guid id, List<PostMaintenanceHitChecklistViewModel> models)
    {
        var maintenanceHit = await _repository.FindAsync(id);
        if (maintenanceHit == null || maintenanceHit.Delete ||
            maintenanceHit.Progress == ImplementationProgress.Complete)
            throw new Exception($"Lượt thực hiện ở trạng thái {maintenanceHit.Progress.GetDescription()}, không thể sửa!");

        // Load tracked
        var maintenanceHitChecklists = await _maintenanceHitChecklistRepository.Queryable()
            .Where(x => x.MaintenanceHitId == id)
            .ToListAsync();

        foreach (var maintenanceHitChecklist in maintenanceHitChecklists)
        {

            var model = models.FirstOrDefault(x => x.EquipmentChecklistId == maintenanceHitChecklist.EquipmentChecklistId);
            if (model == null)
            {
                throw new Exception($"Không tìm thấy EquipmentChecklistId trong hệ thống!");
            }
            _mapper.Map(model, maintenanceHitChecklist);
        }

        await _maintenanceHitChecklistRepository.SaveNowAsync();

        return _mapper.Map<List<MaintenanceHitChecklistViewModel>>(maintenanceHitChecklists);
    }
}
