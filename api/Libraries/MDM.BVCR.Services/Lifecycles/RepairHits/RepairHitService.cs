using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Utility.Enums.Lifecycles;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Equipments;

namespace MDM.BVCR.Services.Lifecycles.RepairHits;

public class RepairHitService : MDMBaseService, IRepairHitService
{
    private readonly IRepository<RepairHit> _repository;
    private readonly IRepository<RepairRequest> _repairRequestRepository;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly Guid _currentUserId;

    public RepairHitService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<RepairHit> repository,
         IRepository<Equipment> equipmentRepository,
        IRepository<RepairRequest> repairRequestRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _repairRequestRepository = repairRequestRepository;
        _equipmentRepository=equipmentRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<RepairHitViewModel>> GetAll()
    {
        var repairHits = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.RepairUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete));

        return repairHits.ProjectTo<RepairHitViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<RepairHitViewModel> Add(PostRepairHitViewModel model)
    {
        var repairRequest = await _repairRequestRepository.FindAsync(model.RepairRequestId);
        if (repairRequest == null || repairRequest.Delete) 
        {
            throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống!");
        }
        repairRequest.Status = RepairRequestStatus.Status9;

        var newData = _mapper.Map<PostRepairHitViewModel, RepairHit>(model);
        newData.Progress = RepairProgress.Progress1;
        newData.CreatorId = _currentUserId;

        await _repository.AddAsync(newData);
        await _repairRequestRepository.UpdateAsync(repairRequest);

        await _repository.SaveNowAsync();

        var repairHit = await  _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.RepairUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .FirstOrDefaultAsync(x => x.Id == newData.Id);
        var result = _mapper.Map<RepairHitViewModel>(repairHit);
        return result;
    }

    public async Task<RepairHitViewModel> Update(Guid id, PostRepairHitViewModel model)
    {
        var repairHit = await _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.RepairUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (repairHit is not { Delete: false })
            throw new Exception("Lượt sửa chữa không tồn tại trong hệ thống.");

        repairHit = _mapper.Map(model, repairHit);
        repairHit.UpdateDate = DateTime.Now;
        repairHit.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(repairHit);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairHitViewModel>(repairHit);
    }

    public async Task<RepairHitViewModel> Delete(Guid id)
    {

        var repairHit = await _repository.QueryableAsNoTracking()
             .Include(x => x.Equipment)
             .Include(x => x.RepairUnit)
             .Include(x => x.SupervisingEngineer)
             .Include(x => x.DepartmentStaff)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (repairHit is not { Delete: false })
            throw new Exception("Lượt sửa chữa không tồn tại trong hệ thống.");

        if (repairHit.Progress == RepairProgress.Progress2)
            throw new Exception("Lượt sửa chữa đã hoàn thành. Không thể xóa");

        repairHit.Delete = true;
        repairHit.DeleteDate = DateTime.Now;
        repairHit.DeletorId = _currentUserId;

        await _repository.UpdateAsync(repairHit);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairHitViewModel>(repairHit);
    }

    public async Task<RepairHitViewModel> Complete(Guid id, CompleteRepairHitViewModel model)
    {
        var repairHit = await _repository.QueryableAsNoTracking()
             .Include(x => x.Equipment)
             .Include(x => x.RepairUnit)
             .Include(x => x.SupervisingEngineer)
             .Include(x => x.DepartmentStaff)
             .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (repairHit is not { Delete: false })
            throw new Exception("Lượt sửa chữa không tồn tại trong hệ thống.");

        if (repairHit.Progress == RepairProgress.Progress2)
            throw new Exception("Lượt sửa chữa đã hoàn thành.");

        var repairRequest = await _repairRequestRepository.FindAsync(repairHit.RepairRequestId);
        if (repairRequest == null || repairRequest.Delete)
        {
            throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống!");
        }
        repairRequest.Status = RepairRequestStatus.Status10;

        repairHit.Progress = RepairProgress.Progress2;
        repairHit.CompleteDate = model.CompleteDate;
        repairHit.EngineerConfirmationDate = model.EngineerConfirmationDate;
        repairHit.Note = repairHit.Note + " " + model.Note;
        repairHit.UpdateDate = DateTime.Now;
        repairHit.Equipment.Status = Utility.Enums.Equipments.EquipmentStatus.Status1;
        repairHit.Equipment.Condition = Utility.Enums.Equipments.EquipmentCondition.Condition2;

        await _repository.UpdateAsync(repairHit);
        await _equipmentRepository.UpdateAsync(repairHit.Equipment);
        await _repository.SaveNowAsync();
        await _equipmentRepository.SaveNowAsync();
        await _repairRequestRepository.SaveNowAsync();
        return _mapper.Map<RepairHitViewModel>(repairHit);
    }

    public async Task<RepairHitViewModel> DepartmentConfirm(Guid id, DepartmentConfirmRepairHitViewModel model)
    {
        var repairHit = await _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.RepairUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (repairHit is not { Delete: false })
            throw new Exception("Lượt sửa chữa không tồn tại trong hệ thống.");


        repairHit.DepartmentStaffId = model.DepartmentStaffId;
        repairHit.DepartmentConfirmationDate = model.DepartmentConfirmationDate;
        repairHit.Quality = model.Quality;
        repairHit.Note = repairHit.Note + " " + model.Note;
        repairHit.UpdateDate = DateTime.Now;

        await _repository.UpdateAsync(repairHit);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairHitViewModel>(repairHit);

    }
}