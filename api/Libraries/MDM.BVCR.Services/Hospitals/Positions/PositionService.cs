using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Services.Hospitals.Positions;

public class PositionService(
    IRepository<Position> repository,
    IMapper mapper,
    IRepository<Staff> staffRepository)
    : IPositionService
{
    public async Task<IQueryable<PositionViewModel>> GetAll()
    {
        var positions = await Task.Run(() => repository.Queryable().Where(x => !x.Delete));

        return positions.ProjectTo<PositionViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<Position> Add(PostPositionViewModel model)
    {
        var newData = mapper.Map<PostPositionViewModel, Position>(model);

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostPositionViewModel model)
    {
        var position = await repository.FindAsync(id);
        if (position is not { Delete: false }) return false;
        position = mapper.Map(model, position);

        position.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(position);
        await repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (staffRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.PositionId == id))
        {
            throw new Exception("Đã có nhân viên thuộc chức vụ này!");
        }

        var position = await repository.FindAsync(id);
        if (position == null) return false;
        position.Delete = true;
        position.UpdateDate = DateTime.Now;
        await repository.UpdateAsync(position);
        await repository.SaveNowAsync();
        return true;
    }
}