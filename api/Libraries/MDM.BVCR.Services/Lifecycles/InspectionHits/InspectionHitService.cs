using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Lifecycles.InspectionHits;

public class InspectionHitService : MDMBaseService, IInspectionHitService
{
    private readonly IRepository<InspectionHit> _repository;
    private readonly Guid _currentUserId;
    private readonly IRepository<InspectionUnit> _inspectionUnitRepository;
    private readonly IRepository<Equipment> _equipmentRepository;
    public InspectionHitService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<InspectionHit> repository,
        IRepository<InspectionUnit> inspectionUnitRepository,
        IRepository<Equipment> equipmentRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _equipmentRepository = equipmentRepository;
        _inspectionUnitRepository = inspectionUnitRepository;
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<InspectionHitViewModel>> GetAll()
    {
        var inspectionHits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.InspectionUnit.CurrentUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete));

        return inspectionHits.ProjectTo<InspectionHitViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<InspectionHit> Add(PostInspectionHitViewModel model)
    {
        var inspectionUnit = await _inspectionUnitRepository.FindAsync(model.InspectionUnitId);
        if (model.InspectionUnitId != null &&  inspectionUnit is not { Delete: false }) throw new Exception($"Không tìm thấy InspectionUnitId {model.InspectionUnitId} trong hệ thống!");

        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        var newData = _mapper.Map<PostInspectionHitViewModel, InspectionHit>(model);
       // newData.Progress = ImplementationProgress.Processing;
        newData.CreatorId = _currentUserId;
        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }

    public async Task<bool> Update(Guid id, PostInspectionHitViewModel model)
    {
        var inspectionHit = await _repository.FindAsync(id);
        if (inspectionHit is not { Delete: false } ||
            inspectionHit.Progress == ImplementationProgress.Complete)
            throw new Exception("Lượt thực hiện ở trạng thái" + inspectionHit.Progress.GetDescription() + ",không thể sửa!");

        var inspectionUnit = await _inspectionUnitRepository.FindAsync(model.InspectionUnitId);
        if (model.InspectionUnitId != null && inspectionUnit is not { Delete: false }) throw new Exception($"Không tìm thấy InspectionUnitId {model.InspectionUnitId} trong hệ thống!");

        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment is not { Delete: false }) throw new Exception($"Không tìm thấy EquipmentId {model.EquipmentId} trong hệ thống!");

        inspectionHit = _mapper.Map(model, inspectionHit);

        inspectionHit.UpdateDate = DateTime.Now;
        inspectionHit.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(inspectionHit);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var inspectionHit = await _repository.FindAsync(id);
        if (inspectionHit is not { Progress: ImplementationProgress.Processing })
            throw new Exception("Lượt thực hiện ở trạng thái" + inspectionHit.Progress.GetDescription() + ",không thể xóa!");
        inspectionHit.Delete = true;
        inspectionHit.DeleteDate = DateTime.Now;
        inspectionHit.DeletorId = _currentUserId;
        await _repository.UpdateAsync(inspectionHit);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Complete(Guid id, CompleteInspectionHitViewModel model)
    {
        var inspectionHit = await _repository.FindAsync(id);
        if (inspectionHit is not { Delete: false } ||
            inspectionHit.Progress == ImplementationProgress.Complete)
            throw new Exception("Lượt thực hiện ở trạng thái" + inspectionHit.Progress.GetDescription() + ",không thể sửa!");
        inspectionHit.Progress = ImplementationProgress.Complete;
        inspectionHit.CompleteDate = model.CompleteDate;
        inspectionHit.EngineerConfirmationDate = model.EngineerConfirmationDate;
        inspectionHit.Note = inspectionHit.Note + " " + model.Note;
        inspectionHit.UpdateDate = DateTime.Now;
        inspectionHit.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(inspectionHit);
        await _repository.SaveNowAsync();
        return true;

    }

    public async Task<bool> DepartmentConfirm(Guid id, DepartmentConfirmInspectionHitViewModel model)
    {
        var inspectionHit = await _repository.FindAsync(id);
        if (inspectionHit is not { Delete: false } ||
            inspectionHit.Progress == ImplementationProgress.Complete)
            throw new Exception("Lượt thực hiện ở trạng thái" + inspectionHit.Progress.GetDescription() + ",không thể sửa!");
        inspectionHit.DepartmentStaffId = model.DepartmentStaffId;
        inspectionHit.DepartmentConfirmationDate = model.DepartmentConfirmationDate;
        inspectionHit.Quality = model.Quality;
        inspectionHit.Note = inspectionHit.Note + " " + model.Note;
        inspectionHit.UpdateDate = DateTime.Now;
        inspectionHit.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(inspectionHit);
        await _repository.SaveNowAsync();
        return true;

    }
}