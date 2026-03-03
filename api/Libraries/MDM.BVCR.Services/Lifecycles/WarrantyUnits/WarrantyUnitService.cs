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

namespace MDM.BVCR.Services.Lifecycles.WarrantyUnits;

public class WarrantyUnitService : MDMBaseService, IWarrantyUnitService
{
    private readonly IRepository<WarrantyUnit> _repository;
    private readonly IRepository<WarrantyHit> _warrantyHitRepository;
    private readonly Guid _currentUserId;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IRepository<Supplier> _supplierRepository;

    public WarrantyUnitService(
        IRepository<WarrantyHit> warrantyHitRepository,
        IRepository<Supplier> supplierRepository,
        IRepository<Equipment> equipmentRepository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<WarrantyUnit> repository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
        _supplierRepository = supplierRepository;
        _equipmentRepository = equipmentRepository;
        _warrantyHitRepository = warrantyHitRepository;
    }

    public async Task<IQueryable<WarrantyUnitViewModel>> GetAll()
    {
        var warrantyUnits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.CurrentUnit)
            .Where(x => !x.Delete));

        return warrantyUnits.ProjectTo<WarrantyUnitViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<WarrantyUnit> Add(PostWarrantyUnitViewModel model)
    {
        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        var supplier = await _supplierRepository.FindAsync(model.CurrentUnitId);
        if (supplier is not { Delete: false }) throw new Exception($"Không tìm thấy CurrentUnitId/SupplierId {model.CurrentUnitId} trong hệ thống!");

        var newData = _mapper.Map<PostWarrantyUnitViewModel, WarrantyUnit>(model);
        newData.CreatorId = _currentUserId;
        if (model.IsUsing = true)
        {
            var oldData = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => x.IsUsing);
            if (oldData != null)
            {
                oldData.IsUsing = false;
                await _repository.UpdateAsync(oldData);
            }
        }   
        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostWarrantyUnitViewModel model)
    {
        var warrantyUnit = await _repository.FindAsync(id);
        if (warrantyUnit is not { Delete: false }) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");

        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        var supplier = await _supplierRepository.FindAsync(model.CurrentUnitId);
        if (supplier is not { Delete: false }) throw new Exception($"Không tìm thấy CurrentUnitId/SupplierId {model.CurrentUnitId} trong hệ thống!");

        if (model.IsUsing = true)
        {
            var oldData = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => x.IsUsing);
            if (oldData != null)
            {
                oldData.IsUsing = false;
                await _repository.UpdateAsync(oldData);
            }
        }
        warrantyUnit = _mapper.Map(model, warrantyUnit);
        warrantyUnit.UpdatorId = _currentUserId;
        warrantyUnit.UpdateDate = DateTime.Now;
        await _repository.UpdateAsync(warrantyUnit);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var warrantyUnit = await _repository.FindAsync(id);
        if (warrantyUnit == null) throw new Exception($"Không tìm thấy Id {id} trong hệ thống!");

        var checkWarrantyHit = await _warrantyHitRepository.QueryableAsNoTracking().Where(x=>!x.Delete && x.WarrantyUnitId==id).FirstOrDefaultAsync();
        if (checkWarrantyHit == null) throw new Exception($"Đơn vị này đã thực hiện bảo hành. Không thể xóa.");

        warrantyUnit.Delete = true;
        warrantyUnit.UpdatorId = _currentUserId;
        warrantyUnit.UpdateDate = DateTime.Now;
        await _repository.UpdateAsync(warrantyUnit);
        await _repository.SaveNowAsync();
        return true;
    }
}