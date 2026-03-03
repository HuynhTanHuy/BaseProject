using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Storages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Storages.InventorySchedules;

public class InventoryScheduleService : MDMBaseService, IInventoryScheduleService
{
    private readonly IRepository<InventorySchedule> _repository;
    private readonly IRepository<InventoryScheduleStaff> _inventoryScheduleStaffRepository;
    private readonly IRepository<InventoryEquipment> _inventoryEquipmentRepository;
    private readonly IRepository<InventoryDepartment> _inventoryDepartmentRepository;
    
    private readonly Guid _currentUserId;

    public InventoryScheduleService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IRepository<InventoryScheduleStaff> inventoryScheduleStaffRepository,
        IRepository<InventoryEquipment> inventoryEquipmentRepository,
        IRepository<InventoryDepartment> inventoryDepartmentRepository,
        IMapper mapper,
        IRepository<InventorySchedule> repository) : base(httpContextAccessor, userRepository, mapper)
    {
        _currentUserId = GetCurrentUserId();
        _repository = repository;
        _inventoryScheduleStaffRepository = inventoryScheduleStaffRepository;
        _inventoryEquipmentRepository = inventoryEquipmentRepository;
        _inventoryDepartmentRepository = inventoryDepartmentRepository;
    }

    public async Task<IQueryable<InventoryScheduleViewModel>> GetAll()
    {
        var inventorySchedules = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Leader)
            .Where(x => !x.Delete));

        return inventorySchedules.ProjectTo<InventoryScheduleViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<InventorySchedule> Add(PostInventoryScheduleViewModel model)
    {
        string datePart = DateTime.Now.ToString("yyMMdd");
        var lastEntry = _repository.QueryableAsNoTracking()
            .Where(x => x.Code.StartsWith($"KKTB.{datePart}"))
            .OrderByDescending(x => x.Code)
            .FirstOrDefault();

        int nextNumber = 1;
        if (lastEntry != null)
        {
            string lastCode = lastEntry.Code;
            string lastNumberPart = lastCode.Substring(lastCode.LastIndexOf('.') + 1);
            if (int.TryParse(lastNumberPart, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        string newCode = $"KKTB.{datePart}.{nextNumber:D4}";

        var existName = _repository.QueryableAsNoTracking()
            .Any(x => x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên lịch kiểm kê {model.Name} đã tồn tại trong hệ thống!");
        }

        if (model.Departments == null || !model.Departments.Any())
        {
            throw new Exception("Danh sách khoa kiểm kê rỗng!");
        }

        var newData = _mapper.Map<InventorySchedule>(model);
        newData.Code = newCode;
        newData.Status = InventoryScheduleStatus.Pending;
        newData.CreatorId = _currentUserId;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }


    public async Task<bool> Update(Guid id, PostInventoryScheduleViewModel model)
    {

        var existName = _repository.QueryableAsNoTracking()
        .Any(x => x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        if (existName)
        {
            throw new Exception($"Tên lịch kiểm kê {model.Name} đã tồn tại trong hệ thống!");
        }

        var inventorySchedule = await _repository.Queryable()
            .Include(x => x.Leader)
            .Include(x => x.Departments).ThenInclude(d => d.Staffs)
         .Include(x => x.Departments).ThenInclude(d => d.Equipments)
         .FirstOrDefaultAsync(x => x.Id == id);

        if (inventorySchedule == null || inventorySchedule.Delete)
            throw new Exception("Không tìm thấy dữ liệu");

        if (inventorySchedule.Status != InventoryScheduleStatus.Pending &&
            inventorySchedule.Status != InventoryScheduleStatus.NotApproved)
            throw new Exception($"Lịch kiểm kê đang ở trạng thái: {inventorySchedule.Status.GetDescription()}. Không thể sửa!");

        foreach (var dept in inventorySchedule.Departments.ToList())
        {

            if (dept.Equipments?.Any() == true)
                _inventoryEquipmentRepository.RemoveRange(dept.Equipments);

            if (dept.Staffs?.Any() == true)
                _inventoryScheduleStaffRepository.RemoveRange(dept.Staffs);

            _inventoryDepartmentRepository.Delete(dept);
        }
        await _repository.SaveNowAsync();
        //await _inventoryEquipmentRepository.SaveNowAsync();
        //await _inventoryScheduleStaffRepository.SaveNowAsync();
        //await _inventoryDepartmentRepository.SaveNowAsync();

        inventorySchedule = _mapper.Map(model, inventorySchedule);
        inventorySchedule.UpdateDate = DateTime.Now;
        inventorySchedule.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(inventorySchedule);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var inventorySchedule = await _repository.FindAsync(id);
        if (inventorySchedule == null || inventorySchedule.Delete) throw new Exception("Không tìm thấy dữ liệu");
        if (inventorySchedule is not { Status: InventoryScheduleStatus.Pending })
            throw new Exception("Lịch kiểm kê đang ở trạng thái: " + inventorySchedule.Status.GetDescription() + ". Không thể xóa!");
        inventorySchedule.Delete = true;
        inventorySchedule.DeleteDate = DateTime.Now;
        inventorySchedule.DeletorId = _currentUserId;

        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Approve(Guid id, ApproveInventoryScheduleViewModel model)
    {
        var inventorySchedule = await _repository.FindAsync(id);
        if (inventorySchedule == null || inventorySchedule.Delete) throw new Exception("Không tìm thấy dữ liệu");
        if (inventorySchedule is not
            {
                Delete: false, Status: InventoryScheduleStatus.Pending or InventoryScheduleStatus.NotApproved
            }) throw new Exception("Lịch kiểm kê đang ở trạng thái: " + inventorySchedule.Status.GetDescription() + ". Không thể duyệt tiếp!");
        //inventorySchedule = _mapper.Map(model, inventorySchedule);
        inventorySchedule.LeaderId = model.LeaderId;
        inventorySchedule.ApprovalDate = model.ApprovalDate;
        inventorySchedule.Status = model.Status;
        inventorySchedule.UpdateDate = DateTime.Now;
        inventorySchedule.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(inventorySchedule);
        await _repository.SaveNowAsync();

        return true;

    }

    public async Task<bool> InProgress(Guid id)
    {
        var inventorySchedule = await _repository.FindAsync(id);
        if (inventorySchedule == null || inventorySchedule.Delete) throw new Exception("Không tìm thấy dữ liệu");
        if (inventorySchedule is not { Delete: false, Status: InventoryScheduleStatus.Completed or InventoryScheduleStatus.InProgress or InventoryScheduleStatus.WaitingForExecution })
            throw new Exception("Lịch kiểm kê đang ở trạng thái: " + inventorySchedule.Status.GetDescription() + ". Không thể cập nhật!");
        inventorySchedule.Status = InventoryScheduleStatus.InProgress;
        inventorySchedule.UpdateDate = DateTime.Now;
        inventorySchedule.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(inventorySchedule);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> Notice(Guid id, DateTime date)
    {
        var inventorySchedule = await _repository.FindAsync(id);
        if (inventorySchedule == null || inventorySchedule.Delete) throw new Exception("Không tìm thấy dữ liệu");
        if (inventorySchedule is not { Delete: false,Status:InventoryScheduleStatus.Aprroved })
        throw new Exception("Lịch kiểm kê đang ở trạng thái: " + inventorySchedule.Status.GetDescription() + ". Không thể gửi thông báo!");
        inventorySchedule.NoticeDate = date;
        inventorySchedule.UpdateDate = DateTime.Now;
        inventorySchedule.UpdatorId = _currentUserId;
        
        await _repository.UpdateAsync(inventorySchedule);
        await _repository.SaveNowAsync();
        
        return true;
    }
}