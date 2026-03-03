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

namespace MDM.BVCR.Services.Lifecycles.InspectionUnits;

public class InspectionUnitService : MDMBaseService, IInspectionUnitService
{
    private readonly IRepository<InspectionUnit> _repository;
    private readonly Guid _currentUserId;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IRepository<Supplier> _supplierRepository;
    public InspectionUnitService(
        IRepository<Supplier> supplierRepository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<InspectionUnit> repository,
        IRepository<Equipment> equipmentRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _equipmentRepository = equipmentRepository;
        _currentUserId = GetCurrentUserId();
        _supplierRepository = supplierRepository;
    }

    public async Task<IQueryable<InspectionUnitViewModel>> GetAll()
    {
        var inspectionUnits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.CurrentUnit)
            .Where(x => !x.Delete));

        return inspectionUnits.ProjectTo<InspectionUnitViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<InspectionUnit> Add(PostInspectionUnitViewModel model)
    {
        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        var supplier = await _supplierRepository.FindAsync(model.CurrentUnitId);
        if (supplier is not { Delete: false }) throw new Exception($"Không tìm thấy CurrentUnitId/SupplierId {model.CurrentUnitId} trong hệ thống!");

        var newData = _mapper.Map<PostInspectionUnitViewModel, InspectionUnit>(model);
        newData.IsUsing = true;
        newData.CreatorId = _currentUserId;

        var oldData = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => x.IsUsing);
        if (oldData != null) 
        { 
            oldData.IsUsing = false;
            oldData.UpdatorId = _currentUserId;
            await _repository.UpdateAsync(oldData);
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostInspectionUnitViewModel model)
    {
        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        var supplier = await _supplierRepository.FindAsync(model.CurrentUnitId);
        if (supplier is not { Delete: false }) throw new Exception($"Không tìm thấy CurrentUnitId/SupplierId {model.CurrentUnitId} trong hệ thống!");


        var inspectionUnit = await _repository.FindAsync(id);
        if (inspectionUnit is not { Delete: false }) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");
        inspectionUnit = _mapper.Map(model, inspectionUnit);

        inspectionUnit.UpdateDate = DateTime.Now;
        inspectionUnit.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(inspectionUnit);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var inspectionUnit = await _repository.FindAsync(id);
        if (inspectionUnit == null) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");
        inspectionUnit.Delete = true;
        inspectionUnit.DeleteDate = DateTime.Now;
        inspectionUnit.DeletorId = _currentUserId;
        await _repository.UpdateAsync(inspectionUnit);
        await _repository.SaveNowAsync();
        return true;
    }
}