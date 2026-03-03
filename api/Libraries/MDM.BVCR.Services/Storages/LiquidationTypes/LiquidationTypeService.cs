using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.LiquidationTypes;

public class LiquidationTypeService(
    IMapper mapper,
    IRepository<LiquidationType> repository)
    : ILiquidationTypeService
{
    public async Task<LiquidationType> Add(PostLiquidationTypeViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => x.Code.ToLower() == model.Code.ToLower() && !x.Delete);
        if (existCode)
        {
            throw new Exception($"Mã phân loại thanh lý {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => x.Name.ToLower() == model.Name.ToLower() && !x.Delete);
        if (existName)
        {
            throw new Exception($"Tên phân loại thanh lý {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostLiquidationTypeViewModel, LiquidationType>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Delete(Guid id)
    {
        var liquidationType = await repository.FindAsync(id);
        if (liquidationType == null || liquidationType.Delete) return false;
        if (liquidationType.IsUsing)
        {
            throw new Exception($"Phân loại thanh lý {liquidationType.Name} đã được sử dụng, không được xóa!");
        }    

        liquidationType.Delete = true;
        liquidationType.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(liquidationType);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<IQueryable<LiquidationTypeViewModel>> GetAll()
    {
        var liquidationTypes = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return liquidationTypes.ProjectTo<LiquidationTypeViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<bool> Update(Guid id, PostLiquidationTypeViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => x.Id != id && x.Code.ToLower() == model.Code.ToLower() && !x.Delete);
        if (existCode)
        {
            throw new Exception($"Mã phân loại thanh lý {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => x.Id != id && x.Name.ToLower() == model.Name.ToLower() && !x.Delete);
        if (existName)
        {
            throw new Exception($"Tên phân loại thanh lý {model.Name} đã tồn tại trong hệ thống!");
        }

        var liquidationType = await repository.FindAsync(id);
        if (liquidationType is not { Delete: false }) return false;
        if (liquidationType.IsUsing && (liquidationType.FromValue != model.FromValue || liquidationType.ToValue != model.ToValue))
        {
            throw new Exception($"Phân loại thanh lý {liquidationType.Name} đã được sử dụng, không được thay đổi giá trị!");
        }

        liquidationType = mapper.Map(model, liquidationType);

        liquidationType.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(liquidationType);
        await repository.SaveNowAsync();
        return true;
    }
}