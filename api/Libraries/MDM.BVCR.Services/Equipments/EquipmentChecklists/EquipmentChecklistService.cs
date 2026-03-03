using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Equipments.EquipmentChecklists;

public class EquipmentChecklistService : MDMBaseService, IEquipmentChecklistService
{
    private readonly IRepository<EquipmentChecklist> _repository;
    private readonly Guid _currentUserId;

    public EquipmentChecklistService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<EquipmentChecklist> repository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<EquipmentChecklist> Add(PostEquipmentChecklistViewModel model)
    {
        var newData = _mapper.Map<PostEquipmentChecklistViewModel, EquipmentChecklist>(model);
        newData.CreatorId = _currentUserId;
        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }
    public async Task<bool> Delete(Guid id)
    {
        var checklist = await _repository.FindAsync(id);
        if (checklist == null) return false;
        checklist.Delete = true;
        checklist.DeleteDate = DateTime.Now;
        checklist.DeletorId = _currentUserId;
        await _repository.UpdateAsync(checklist);
        await _repository.SaveNowAsync();
        return true;

    }
    public async Task<bool> DeleteMultiple(Guid equipmentId)
    {
        var checklists = await _repository.Queryable()
            .Where(x => x.EquipmentId == equipmentId && !x.Delete)
            .ToListAsync();

        if (!checklists.Any())
            return false;

        var now = DateTime.Now;

        foreach (var checklist in checklists)
        {
            checklist.Delete = true;
            checklist.DeleteDate = now;
            checklist.DeletorId = _currentUserId;
        }
        await _repository.UpdateRangeAsync(checklists);
        await _repository.SaveNowAsync();

        return true;
    }


    public async Task<IQueryable<EquipmentChecklistViewModel>> GetAll()
    {
        var checklists = await _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.Checklist)
            .Where(x => !x.Delete)
            .ToListAsync();

        var grouped = checklists
      .GroupBy(x => x.EquipmentId)
      .Select(g => new EquipmentChecklistViewModel
      {
          CreateDate = g.First().CreateDate,
          EquipmentId = g.Key,
          EquipmentCode = g.First().Equipment.Code,
          EquipmentName = g.First().Equipment.Name,

          // đếm checklist
          ChecklistCount = g.Count(x => x.ChecklistId != null),

          EquipmentChecklistId = g
        
                .Select(x => x.Id)
                .Distinct()
                .ToList(),
          // List<string>
          ChecklistId = g
              .Where(x => x.Checklist != null)
              .Select(x => x.ChecklistId)
              .Distinct()
              .ToList(),

          ChecklistName = g
              .Where(x => x.Checklist != null)
              .Select(x => x.Checklist.Name)
              .Distinct()
              .ToList(),

          ChecklistCode = g
              .Where(x => x.Checklist != null)
              .Select(x => x.Checklist.Code)
              .Distinct()
              .ToList(),

          ChecklistNote = g
              .Where(x => !string.IsNullOrWhiteSpace(x.Checklist.Note))
              .Select(x => x.Checklist.Note)
              .Distinct()
              .ToList(),

          Content = g
              .Where(x => x.Checklist != null)
              .Select(x => x.Content)
              .Distinct()
              .ToList(),
          
              

          IsUsing = false
      });


        return grouped.AsQueryable();
    }








    public async Task<bool> Update(Guid id, PostEquipmentChecklistViewModel model)
    {
        var checklist = await _repository.FindAsync(id);
        if (checklist is not { Delete: false }) return false;
        checklist = _mapper.Map(model, checklist);

        checklist.UpdateDate = DateTime.Now;
        checklist.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(checklist);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<List<EquipmentChecklist>> AddMultiple(Guid equipmentId, List<PostEquipmentChecklistViewModel> models)
    {
        var oldEntities = await _repository.Queryable().Where(x => x.EquipmentId == equipmentId).ToListAsync();
        if (oldEntities.Any())
        {
            _repository.RemoveRange(oldEntities);
        }

        var resultList = new List<EquipmentChecklist>();

        foreach (var model in models)
        {
            var entity = _mapper.Map<PostEquipmentChecklistViewModel, EquipmentChecklist>(model);
            entity.EquipmentId = equipmentId;
            entity.CreatorId = _currentUserId;
       

            resultList.Add(entity);
        }

        if (resultList.Any())
        {
            await _repository.AddRangeAsync(resultList);
        }

        await _repository.SaveNowAsync();

        return resultList;
    }


    public async Task<bool> UpdateMultiple(Guid equipmentId, List<PostEquipmentChecklistViewModel> models)
    {
        var existingChecklists = await _repository.Queryable()
            .Where(x => x.EquipmentId == equipmentId && !x.Delete).ToListAsync();

        var existingDict = existingChecklists.ToDictionary(x => x.ChecklistId, x => x);

        var now = DateTime.Now;

        var toAdd = new List<EquipmentChecklist>();
        var toUpdate = new List<EquipmentChecklist>();
        var toDelete = new List<EquipmentChecklist>();

        foreach (var model in models)
        {
            if (model.ChecklistId.HasValue && existingDict.TryGetValue(model.ChecklistId.Value, out var existing))
            {
                // Update nếu thay đổi
                if (existing.Content != model.Content || existing.IsUsing != model.IsUsing)
                {
                    _mapper.Map(model, existing);
                    existing.UpdateDate = now;
                    existing.UpdatorId = _currentUserId;
                    toUpdate.Add(existing);
                }
                existingDict.Remove(model.ChecklistId.Value);
            }
            else
            {
                // Thêm mới
                var newEntity = _mapper.Map<EquipmentChecklist>(model);
                newEntity.EquipmentId = equipmentId;
                newEntity.CreatorId = _currentUserId;
                newEntity.CreateDate = now;
                toAdd.Add(newEntity);
            }
        }

        // 3. Xóa những record không còn trên UI
        foreach (var leftover in existingDict.Values)
        {
            leftover.Delete = true;
            leftover.UpdateDate = now;
            leftover.UpdatorId = _currentUserId;
            toUpdate.Add(leftover);
        }

        // 4. Thực hiện 1 lần
        if (toAdd.Any())
            await _repository.AddRangeAsync(toAdd);

        if (toUpdate.Any())
            await _repository.UpdateRangeAsync(toUpdate);

        await _repository.SaveNowAsync();
        return true;
    }

}
