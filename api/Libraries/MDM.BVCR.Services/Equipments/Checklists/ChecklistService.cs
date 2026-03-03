using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using Microsoft.AspNetCore.Http;

namespace MDM.BVCR.Services.Equipments.Checklists;

public class ChecklistService : MDMBaseService, IChecklistService
{
    private readonly IRepository<Checklist> _repository;
    private readonly IRepository<EquipmentChecklist> _equipmentChecklistRepository;

    private readonly Guid _currentUserId;

    public ChecklistService(
        IRepository<Checklist> repository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<EquipmentChecklist> equipmentChecklistRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _equipmentChecklistRepository = equipmentChecklistRepository;

        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<ChecklistViewModel>> GetAll()
    {
        var checklists = await Task.Run(() => _repository.QueryableAsNoTracking().Where(x => !x.Delete));

        return checklists.ProjectTo<ChecklistViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<Checklist> Add(PostChecklistViewModel model)
    {
        var existCode = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã danh mục kiểm tra {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên danh mục kiểm tra {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = _mapper.Map<PostChecklistViewModel, Checklist>(model);
        newData.CreatorId = _currentUserId;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostChecklistViewModel model)
    {
        var existCode = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
        if (existCode)
        {
            throw new Exception($"Mã danh mục kiểm tra {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên danh mục kiểm tra {model.Name} đã tồn tại trong hệ thống!");
        }

        var checklist = await _repository.FindAsync(id);
        if (checklist is not { Delete: false }) return false;
        checklist = _mapper.Map(model, checklist);

        checklist.UpdateDate = DateTime.Now;
        checklist.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(checklist);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        if (_equipmentChecklistRepository.QueryableAsNoTracking().Any(x => !x.Delete && x.ChecklistId == id))
        {
            throw new Exception("Danh mục kiểm tra đang được sử dụng!");
        }

        var checklist = await _repository.FindAsync(id);
        if (checklist == null) return false;
        checklist.Delete = true;
        checklist.DeleteDate = DateTime.Now;
        checklist.DeletorId = _currentUserId;
        await _repository.UpdateAsync(checklist);
        await _repository.SaveNowAsync();
        return true;
    }
}
