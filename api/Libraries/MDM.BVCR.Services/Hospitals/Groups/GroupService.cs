using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Services.Hospitals.Groups;

public class GroupService(
    IRepository<Group> repository,
    IMapper mapper,
    IRepository<Staff> staffRepository) : IGroupService
{
    public async Task<IQueryable<GroupViewModel>> GetAll()
    {
        var groups = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return groups.ProjectTo<GroupViewModel>(mapper.ConfigurationProvider);
    }
    
    public async Task<Group> Add(PostGroupViewModel model)
    {
        var newData = mapper.Map<PostGroupViewModel, Group>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostGroupViewModel model)
    {
        var group = await repository.FindAsync(id);
        if (group is not { Delete: false }) return false;
        group = mapper.Map(model, group);

        group.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(group);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (staffRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.GroupId == id))
        {
            throw new Exception("Đã có nhân viên thuộc tổ này!");
        }

        var group = await repository.FindAsync(id);
        if (group == null) return false;
        group.Delete = true;
        group.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(group);
        await repository.SaveNowAsync();
        return true;
    }
}