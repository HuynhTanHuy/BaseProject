using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Lifecycles.RepairUnits;

public class RepairUnitService : MDMBaseService, IRepairUnitService
{
    private readonly IRepository<RepairUnit> _repository;
    private readonly Guid _currentUserId;

    public RepairUnitService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<RepairUnit> repository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<RepairUnitViewModel>> GetAll()
    {
        var repairUnits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.CurrentUnit)
            .Where(x => !x.Delete));
        return repairUnits.ProjectTo<RepairUnitViewModel>(_mapper.ConfigurationProvider);
    }
    public async Task<IQueryable<RepairUnitInfoViewModel>> GetByEquipmentId(Guid id)
    {
        var repairUnits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.CurrentUnit).ThenInclude(x=>x.Place)
            .Where(x => !x.Delete && x.EquipmentId.Equals(id)));
        return repairUnits.ProjectTo<RepairUnitInfoViewModel>(_mapper.ConfigurationProvider).AsQueryable();
    }
    public async Task<RepairUnitViewModel> Add(PostRepairUnitViewModel model)
    {
        var newData = _mapper.Map<PostRepairUnitViewModel, RepairUnit>(model);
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

        var repairUnit = await  _repository.QueryableAsNoTracking()
           .Include(x => x.Equipment)
           .Include(x => x.CurrentUnit)
           .FirstOrDefaultAsync(x => x.Id == newData.Id);
        var result = _mapper.Map<RepairUnitViewModel>(repairUnit);
        return result;
    }

    public async Task<RepairUnitViewModel> Update(Guid id, PostRepairUnitViewModel model)
    {
        var repairUnit = await  _repository.QueryableAsNoTracking()
           .Include(x => x.Equipment)
           .Include(x => x.CurrentUnit)
           .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (repairUnit is not { Delete: false }) throw new Exception("Đơn vị sửa chữa không tồn tại trong hệ thống.");
        repairUnit = _mapper.Map(model, repairUnit);

        repairUnit.UpdateDate = DateTime.Now;
        repairUnit.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(repairUnit);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairUnitViewModel>(repairUnit);
    }

    public async Task<RepairUnitViewModel> Delete(Guid id)
    {
        var repairUnit = await _repository.QueryableAsNoTracking()
           .Include(x => x.Equipment)
           .Include(x => x.CurrentUnit)
           .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairUnit == null) throw new Exception("Đơn vị sửa chữa không tồn tại trong hệ thống.");
        repairUnit.Delete = true;
        repairUnit.DeleteDate = DateTime.Now;
        repairUnit.DeletorId = _currentUserId;
        await _repository.UpdateAsync(repairUnit);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairUnitViewModel>(repairUnit);
    }
}