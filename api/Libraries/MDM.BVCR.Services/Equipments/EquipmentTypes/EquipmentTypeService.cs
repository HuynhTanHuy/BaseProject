using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.EquipmentTypes;

public class EquipmentTypeService(
    IRepository<EquipmentType> repository,
    IMapper mapper,
    IRepository<Equipment> equipmentRepository)
    : IEquipmentTypeService
{
    public async Task<IQueryable<EquipmentTypeViewModel>> GetAll()
    {
        var equipmentTypes = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return equipmentTypes.ProjectTo<EquipmentTypeViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<EquipmentType> Add(PostEquipmentTypeViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã loại thiết bị {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên loại thiết bị {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostEquipmentTypeViewModel, EquipmentType>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostEquipmentTypeViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã loại thiết bị {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên loại thiết bị {model.Name} đã tồn tại trong hệ thống!");
        }

        var equipmentType = await repository.FindAsync(id);
        if (equipmentType is not { Delete: false }) return false;
        equipmentType = mapper.Map(model, equipmentType);

        equipmentType.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(equipmentType);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (equipmentRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.EquipmentTypeId == id))
        {
            throw new Exception("Loại thiết bị đã được sử dụng!");
        }
        
        var equipmentType = await repository.FindAsync(id);
        if (equipmentType == null) return false;
        equipmentType.Delete = true;
        equipmentType.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(equipmentType);
        await repository.SaveNowAsync();
        return true;
    }
}