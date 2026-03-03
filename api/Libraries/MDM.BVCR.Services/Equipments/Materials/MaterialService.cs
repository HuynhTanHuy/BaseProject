using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Equipments.Materials;

public class MaterialService : MDMBaseService, IMaterialService
{
    private readonly IRepository<Material> _repository;
    private readonly Guid _currentUserId;

    public MaterialService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<Material> repository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<Material> Add(PostMaterialViewModel model)
    {
        var existCode = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã vật tư không tiêu hao {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên vật tư không tiêu hao {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = _mapper.Map<PostMaterialViewModel, Material>(model);
        newData.CreatorId = _currentUserId;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Delete(Guid id)
    {
        var material = await _repository.FindAsync(id);
        if (material is not { Delete: false }) return false;
        material.Delete = true;
        material.DeleteDate = DateTime.Now;
        material.DeletorId = _currentUserId;

        await _repository.UpdateAsync(material);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<IQueryable<MaterialViewModel>> GetAll()
    {
        var materials = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.MaterialGroup)
            .Include(x => x.Equipment)
            .Where(x => !x.Delete)
        );

        return materials.ProjectTo<MaterialViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<bool> Update(Guid id, PostMaterialViewModel model)
    {
        var existCode = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã vật tư không tiêu hao {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên vật tư không tiêu hao {model.Name} đã tồn tại trong hệ thống!");
        }

        var material = await _repository.FindAsync(id);
        if (material is not { Delete: false }) return false;
        material = _mapper.Map(model, material);

        material.UpdateDate = DateTime.Now;
        material.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(material);
        await _repository.SaveNowAsync();
        return true;
    }
}