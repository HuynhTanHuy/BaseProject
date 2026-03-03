using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Equipments.MaterialManagements;

public class MaterialManagementService : MDMBaseService, IMaterialManagementService
{
    private readonly IRepository<MaterialManagement> _repository;
    private readonly Guid _currentUserId;

    public MaterialManagementService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<MaterialManagement> repository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<MaterialManagementViewModel>> GetAll()
    {
        var materialManagements = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Material)
            .Include(x => x.Group)
            .Include(x => x.Management)
            .Include(x => x.UsingStaff)
            .Include(x => x.Department)
            .Where(x => !x.Delete));

        return materialManagements.ProjectTo<MaterialManagementViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<MaterialManagement> Add(PostMaterialManagementViewModel model)
    {
        var newData = _mapper.Map<PostMaterialManagementViewModel, MaterialManagement>(model);
        newData.IsUsing = true;
        newData.CreatorId = _currentUserId;

        var oldData = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => x.IsUsing && x.MaterialId == model.MaterialId);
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
}