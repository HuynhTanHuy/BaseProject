using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.FundingSources;

public class FundingSourceService(
    IRepository<FundingSource> repository,
    IMapper mapper,
    IRepository<Equipment> equipmentRepository) : IFundingSourceService
{
    public async Task<IQueryable<FundingSourceViewModel>> GetAll()
    {
        var fundingSources = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return fundingSources.ProjectTo<FundingSourceViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<FundingSource> Add(PostFundingSourceViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã nguồn kinh phí {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên nguồn kinh phí {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostFundingSourceViewModel, FundingSource>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostFundingSourceViewModel model)
    {
        var existCode = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã nguồn kinh phí {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên nguồn kinh phí {model.Name} đã tồn tại trong hệ thống!");
        }

        var fundingSource = await repository.FindAsync(id);
        if (fundingSource is not { Delete: false }) return false;
        fundingSource = mapper.Map(model, fundingSource);

        fundingSource.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(fundingSource);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (equipmentRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.FundingSourceId == id))
        {
            throw new Exception("Nguồn kinh phí đã được sử dụng!");
        }

        var fundingSource = await repository.FindAsync(id);
        if (fundingSource == null) return false;
        fundingSource.Delete = true;
        fundingSource.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(fundingSource);
        await repository.SaveNowAsync();
        return true;
    }
}
