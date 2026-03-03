using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.FormingMethods;

public class FormingMethodService(
    IRepository<FormingMethod> repository,
    IMapper mapper,
    IRepository<Equipment> equipmentRepository) : IFormingMethodService
{
    public async Task<IQueryable<FormingMethodViewModel>> GetAll()
    {
        var formingMethods = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return formingMethods.ProjectTo<FormingMethodViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<FormingMethod> Add(PostFormingMethodViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã phương thức hình thành {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên phương thức hình thành {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostFormingMethodViewModel, FormingMethod>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostFormingMethodViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã phương thức hình thành {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên phương thức hình thành {model.Name} đã tồn tại trong hệ thống!");
        }

        var formingMethod = await repository.FindAsync(id);
        if (formingMethod is not { Delete: false }) return false;
        formingMethod = mapper.Map(model, formingMethod);

        formingMethod.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(formingMethod);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (equipmentRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.FormingMethodId == id))
        {
            throw new Exception("Phương thức hình thành đã được sử dụng!");
        }

        var formingMethod = await repository.FindAsync(id);
        if (formingMethod == null) return false;
        formingMethod.Delete = true;
        formingMethod.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(formingMethod);
        await repository.SaveNowAsync();
        return true;
    }
}
