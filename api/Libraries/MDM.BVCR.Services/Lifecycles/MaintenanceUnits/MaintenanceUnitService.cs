using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Lifecycles.MaintenanceUnits;

public class MaintenanceUnitService : MDMBaseService, IMaintenanceUnitService
{
    private readonly IRepository<MaintenanceUnit> _repository;
    private readonly Guid _currentUserId;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IRepository<Supplier> _supplierRepository;

    public MaintenanceUnitService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<MaintenanceUnit> repository,
        IRepository<Equipment> equipmentRepository,
        IRepository<Supplier> supplierRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _currentUserId = GetCurrentUserId();
        _repository = repository;
        _equipmentRepository = equipmentRepository;
        _supplierRepository = supplierRepository;
    }

    public async Task<IQueryable<MaintenanceUnitViewModel>> GetAll()
    {
        var maintenanceUnits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.CurrentUnit)
            .Where(x => !x.Delete));

        return maintenanceUnits.ProjectTo<MaintenanceUnitViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<MaintenanceUnit> Add(PostMaintenanceUnitViewModel model)
    {
        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        var supplier = await _supplierRepository.FindAsync(model.CurrentUnitId);
        if (supplier is not { Delete: false }) throw new Exception($"Không tìm thấy CurrentUnitId/SupplierId {model.CurrentUnitId} trong hệ thống!");

        var newData = _mapper.Map<PostMaintenanceUnitViewModel, MaintenanceUnit>(model);

        var oldData = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => x.IsUsing);
        if (oldData != null)
        {
            oldData.IsUsing = false;
            await _repository.UpdateAsync(oldData);
        }

        newData.IsUsing = true;
        newData.CreatorId = _currentUserId;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostMaintenanceUnitViewModel model)
    {
        var maintenanceUnit = await _repository.FindAsync(id);
        if (maintenanceUnit is not { Delete: false })
            throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");

        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        var supplier = await _supplierRepository.FindAsync(model.CurrentUnitId);
        if (supplier is not { Delete: false }) throw new Exception($"Không tìm thấy CurrentUnitId/SupplierId {model.CurrentUnitId} trong hệ thống!");

        maintenanceUnit = _mapper.Map(model, maintenanceUnit);
        maintenanceUnit.UpdatorId = _currentUserId;
        maintenanceUnit.UpdateDate = DateTime.Now;
        await _repository.UpdateAsync(maintenanceUnit);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var maintenanceUnit = await _repository.FindAsync(id);
        if (maintenanceUnit == null)
            throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");
        maintenanceUnit.Delete = true;
        maintenanceUnit.UpdatorId = _currentUserId;
        maintenanceUnit.UpdateDate = DateTime.Now;
        await _repository.UpdateAsync(maintenanceUnit);
        await _repository.SaveNowAsync();
        return true;
    }
}