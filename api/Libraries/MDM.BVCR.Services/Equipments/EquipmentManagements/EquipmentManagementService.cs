using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Equipments.EquipmentManagements;

public class EquipmentManagementService : MDMBaseService, IEquipmentManagementService
{
    private readonly IRepository<EquipmentManagement> _repository;
    private readonly Guid _currentUserId;

    public EquipmentManagementService(
        IRepository<EquipmentManagement> repository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<EquipmentManagementViewModel>> GetAll()
    {
        var equipmentManagements = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.Group)
            .Include(x => x.Management)
            .Include(x => x.UsingStaff)
            .Include(x => x.Department)
            .Include(x => x.Storage)
            .Where(x => !x.Delete));

        return equipmentManagements.ProjectTo<EquipmentManagementViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<EquipmentManagement> Add(PostEquipmentManagementViewModel model)
    {
        var newData = _mapper.Map<PostEquipmentManagementViewModel, EquipmentManagement>(model);
        newData.IsUsing = true;
        newData.CreatorId = _currentUserId;

        var oldData = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => x.IsUsing && x.EquipmentId == model.EquipmentId);
        if (oldData != null)
        {
            oldData.IsUsing = false;
            await _repository.UpdateAsync(oldData);
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }
}