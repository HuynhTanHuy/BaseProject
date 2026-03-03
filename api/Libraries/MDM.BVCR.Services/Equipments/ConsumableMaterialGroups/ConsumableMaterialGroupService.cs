using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.ConsumableMaterialGroups;

public class ConsumableMaterialGroupService(
    IMapper mapper,
    IRepository<ConsumableMaterialGroup> repository,
    IRepository<ConsumableMaterial> consumableMaterialRepository)
    : IConsumableMaterialGroupService
{
    public async Task<IQueryable<ConsumableMaterialGroupViewModel>> GetAll()
    {
        var consumableMaterialGroups = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return consumableMaterialGroups.ProjectTo<ConsumableMaterialGroupViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<ConsumableMaterialGroup> Add(PostConsumableMaterialGroupViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã nhóm vật tư tiêu hao {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên nhóm vật tư tiêu hao {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostConsumableMaterialGroupViewModel, ConsumableMaterialGroup>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostConsumableMaterialGroupViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã nhóm vật tư tiêu hao {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên nhóm vật tư tiêu hao {model.Name} đã tồn tại trong hệ thống!");
        }

        var consumableMaterialGroup = await repository.FindAsync(id);
        if (consumableMaterialGroup is not { Delete: false }) return false;
        consumableMaterialGroup = mapper.Map(model, consumableMaterialGroup);

        consumableMaterialGroup.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(consumableMaterialGroup);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (consumableMaterialRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.ConsumableMaterialGroupId == id))
        {
            throw new Exception("Nhóm vật tư tiêu hao đã được sử dụng!");
        }

        var consumableMaterialGroup = await repository.FindAsync(id);
        if (consumableMaterialGroup == null) return false;
        consumableMaterialGroup.Delete = true;
        consumableMaterialGroup.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(consumableMaterialGroup);
        await repository.SaveNowAsync();
        return true;
    }
}