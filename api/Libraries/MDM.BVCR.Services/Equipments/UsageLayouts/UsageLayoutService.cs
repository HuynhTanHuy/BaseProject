using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.UsageLayouts;

public class UsageLayoutService(
    IRepository<UsageLayout> repository,
    IMapper mapper,
    IRepository<Equipment> equipmentRepository) : IUsageLayoutService
{
    public async Task<IQueryable<UsageLayoutViewModel>> GetAll()
    {
        var usageLayouts = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return usageLayouts.ProjectTo<UsageLayoutViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<UsageLayout> Add(PostUsageLayoutViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã hình thức bố trí sử dụng {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên hình thức bố trí sử dụng {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostUsageLayoutViewModel, UsageLayout>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostUsageLayoutViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã hình thức bố trí sử dụng {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên hình thức bố trí sử dụng {model.Name} đã tồn tại trong hệ thống!");
        }

        var usageLayout = await repository.FindAsync(id);
        if (usageLayout is not { Delete: false }) return false;
        usageLayout = mapper.Map(model, usageLayout);

        usageLayout.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(usageLayout);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (equipmentRepository.QueryableAsNoTracking().Any(x => x.UsageLayoutId == id))
        {
            throw new Exception("Hình thức bố trí sử dụng đã được sử dụng!");
        }

        var usageLayout = await repository.FindAsync(id);
        if (usageLayout == null) return false;
        usageLayout.Delete = true;
        usageLayout.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(usageLayout);
        await repository.SaveNowAsync();
        return true;
    }
}
