using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Equipments.LendingUnits;

public class LendingUnitService : MDMBaseService, ILendingUnitService
{
    private readonly IRepository<LendingUnit> _repository;
    private readonly Guid _currentUserId;

    public LendingUnitService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<LendingUnit> repository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<LendingUnitViewModel>> GetAll()
    {
        var inspectionUnits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.Supplier)
            .Where(x => !x.Delete));

        return inspectionUnits.ProjectTo<LendingUnitViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<LendingUnit> Add(PostLendingUnitViewModel model)
    {
        var newData = _mapper.Map<PostLendingUnitViewModel, LendingUnit>(model);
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

    public async Task<bool> Update(Guid id, PostLendingUnitViewModel model)
    {
        var inspectionUnit = await _repository.FindAsync(id);
        if (inspectionUnit is not { Delete: false }) return false;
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
        if (inspectionUnit == null) return false;
        inspectionUnit.Delete = true;
        inspectionUnit.DeleteDate = DateTime.Now;
        inspectionUnit.DeletorId = _currentUserId;
        await _repository.UpdateAsync(inspectionUnit);
        await _repository.SaveNowAsync();
        return true;
    }
}