using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.MaterialGroups;

public class MaterialGroupService(
    IMapper mapper,
    IRepository<MaterialGroup> repository,
    IRepository<Material> materialRepository)
    : IMaterialGroupService
{
    public async Task<IQueryable<MaterialGroupViewModel>> GetAll()
    {
        var materialGroups = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return materialGroups.ProjectTo<MaterialGroupViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<MaterialGroup> Add(PostMaterialGroupViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã nhóm vật tư không tiêu hao {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên nhóm vật tư không tiêu hao {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostMaterialGroupViewModel, MaterialGroup>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostMaterialGroupViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã nhóm vật tư không tiêu hao {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên nhóm vật tư không tiêu hao {model.Name} đã tồn tại trong hệ thống!");
        }

        var materialGroup = await repository.FindAsync(id);
        if (materialGroup is not { Delete: false }) return false;
        materialGroup = mapper.Map(model, materialGroup);

        materialGroup.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(materialGroup);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (materialRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.MaterialGroupId == id))
        {
            throw new Exception("Nhóm vật tư không tiêu hao đã được sử dụng!");
        }

        var materialGroup = await repository.FindAsync(id);
        if (materialGroup == null) return false;
        materialGroup.Delete = true;
        materialGroup.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(materialGroup);
        await repository.SaveNowAsync();
        return true;
    }
}