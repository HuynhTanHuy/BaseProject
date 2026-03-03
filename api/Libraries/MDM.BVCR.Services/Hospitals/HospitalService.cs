using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using AutoMapper;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using AutoMapper.QueryableExtensions;

namespace MDM.BVCR.Services.Hospitals;

public class HospitalService(
    IRepository<Hospital> repository,
    IMapper mapper) :  IHospitalService
{
    public async Task<IQueryable<HospitalViewModel>> GetAll()
    {
        var hospitals = await Task.Run(() => repository.QueryableAsNoTracking().Where(x => !x.Delete));

        return hospitals.ProjectTo<HospitalViewModel>(mapper.ConfigurationProvider);
    }
        
    public async Task<HospitalViewModel> GetById(Guid id)
    {
        var hospital = await Task.Run(() => repository.QueryableAsNoTracking().FirstOrDefault(x => !x.Delete && x.Id.Equals(id)));

        return mapper.Map<Hospital, HospitalViewModel>(hospital);
    }
        
    public async Task<HospitalViewModel> Add(PostHospitalViewModel model)
    {
        if (repository.Queryable().Any(x => x.Code.Trim() == model.Code.Trim()))
        {
            throw new Exception("Mã bệnh viện đã tồn tại.");
        }

        var newData = mapper.Map<PostHospitalViewModel, Hospital>(model);

        var result = await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return mapper.Map<Hospital, HospitalViewModel>(result);
    }

    public async Task<bool> Delete(Guid id)
    {
        var hospital = await repository.FindAsync(id);

        if (hospital == null) return false;
        hospital.Delete = true;
        hospital.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(hospital);
        await repository.SaveNowAsync();
        return true;

    }

    public async Task<bool> Update(Guid id, PostHospitalViewModel model)
    {
        if (repository.Queryable().Any(x => x.Delete == false && x.Id != id && x.Code.Trim() == model.Code.Trim()))
        {
            throw new Exception("Mã bệnh viện đã tồn tại.");
        }

        var data = await repository.FindAsync(id);

        if (data is not { Delete: false }) return false;
        data = mapper.Map(model, data);
        data.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(data);
        await repository.SaveNowAsync();
        return true;
    }
}