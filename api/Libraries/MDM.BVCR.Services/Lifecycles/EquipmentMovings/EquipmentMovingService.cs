using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Lifecycles.EquipmentMovings;

public class EquipmentMovingService : MDMBaseService, IEquipmentMovingService
{
    private readonly Guid _currentUserId;

    private readonly IRepository<EquipmentMoving> _repository;
    private readonly IRepository<RepairRequest> _repairRequestRepository;
    private readonly IRepository<RepairUnit> _repairUnitRepository;

    public EquipmentMovingService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<EquipmentMoving> repository,
        IRepository<RepairUnit> repairUnitRepository,
        IRepository<RepairRequest> repairRequestRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _currentUserId = GetCurrentUserId();
        _repository = repository;
        _repairRequestRepository = repairRequestRepository;
        _repairUnitRepository = repairUnitRepository;
    }

    public async Task<IQueryable<EquipmentMovingViewModel>> GetAll()
    {
        var equipmentMovings = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.DeliveredEngineer)
            .Include(x => x.DeliveredDepartment)
            .Include(x => x.ReceivedEngineer)
            .Include(x => x.ReceivedDepartment)
            .Where(x => !x.Delete));

        return equipmentMovings.ProjectTo<EquipmentMovingViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<EquipmentMovingViewModel> Add(PostEquipmentMovingViewModel model)
    {
        var repairUnit = await _repairUnitRepository.FindAsync(model.RepairUnitId);
        if (repairUnit == null || repairUnit.Delete)
        {
            throw new Exception("Chưa có đơn vị sửa chữa bên ngoài. Vui lòng thêm đơn vị sửa chữa trước!");
        }
        string datePart = DateTime.Now.ToString("yyMMdd");
        var lastEntry = _repository.QueryableAsNoTracking().Where(x => x.Code.StartsWith($"DNMS.{datePart}")).OrderByDescending(x => x.Code).FirstOrDefault();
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
        string newCode = $"CTB.{datePart}.{nextNumber:D4}";

        var repairRequest = await _repairRequestRepository.FindAsync(model.RepairRequestId);
        if (repairRequest == null || repairRequest.Delete) 
        {
            throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống!");
        }

        if (repairRequest.Status == RepairRequestStatus.Status10)
        {
            throw new Exception($"Yêu cầu sửa chữa đã hoàn thành, không được chuyển thiết bị!");
        }

        repairRequest.Status = repairRequest.Review switch
        {
            RepairRequestReview.Review4 => RepairRequestStatus.Status11,
            RepairRequestReview.Review5 => RepairRequestStatus.Status12,
            _ => repairRequest.Status
        };
        
        var newData = _mapper.Map<PostEquipmentMovingViewModel, EquipmentMoving>(model);
        newData.Code = newCode;
        newData.Name = $"Chuyển thiết bị ra ngoài {newCode}";
        newData.CreatorId = _currentUserId;
        await _repository.AddAsync(newData);

        repairRequest.EquipmentMovingId = newData.Id;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;
        await _repairRequestRepository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();

        var result = _mapper.Map<EquipmentMovingViewModel>(newData);
        return result;
    }

    public async Task<EquipmentMovingViewModel> Receive(Guid id, ReceiveEquipmentViewModel model)
    {
        var equipmentMoving = await _repository.QueryableAsNoTracking()
           .Include(x => x.DeliveredEngineer)
           .Include(x => x.DeliveredDepartment)
           .Include(x => x.ReceivedEngineer)
           .Include(x => x.ReceivedDepartment)
           .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (equipmentMoving == null || equipmentMoving.Delete)
        {
            throw new Exception("Điều chuyển thiết bị không tồn tại trong hệ thống!");
        }

        var repairRequest = await _repairRequestRepository.FindAsync(equipmentMoving.RepairRequestId);
        if (repairRequest.Status == RepairRequestStatus.Status10)
        {
            throw new Exception("Yêu cầu sửa chữa đã hoàn thành, không được nhận thiết bị!");
        }

        repairRequest.Status = RepairRequestStatus.Status10;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;
        await _repairRequestRepository.UpdateAsync(repairRequest);

        equipmentMoving.MovingInDate = model.MovingInDate;
        equipmentMoving.ReceivedEngineerId = model.ReceivedEngineerId;
        equipmentMoving.DeliveredUnitStaff = model.DeliveredUnitStaff;
        equipmentMoving.UpdateDate = DateTime.Now;
        equipmentMoving.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(equipmentMoving);

        await _repository.SaveNowAsync();
        return _mapper.Map<EquipmentMovingViewModel>(equipmentMoving);
    }

    public async Task<EquipmentMovingViewModel> DepartmentConfirm(Guid id, DepartmentConfirmEquipmentMovingViewModel model)
    {
        var equipmentMoving = await _repository.QueryableAsNoTracking()
           .Include(x => x.DeliveredEngineer)
           .Include(x => x.DeliveredDepartment)
           .Include(x => x.ReceivedEngineer)
           .Include(x => x.ReceivedDepartment)
           .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (equipmentMoving == null || equipmentMoving.Delete)
        {
            throw new Exception("Điều chuyển thiết bị không tồn tại trong hệ thống!");
        }

        if (model.MovingOut)
        {
            equipmentMoving.DeliveredDepartmentId = model.DepartmentId;
        }
        else
        {
            equipmentMoving.ReceivedDepartmentId = model.DepartmentId;
        }

        await _repository.UpdateAsync(equipmentMoving);
        await _repository.SaveNowAsync();
        return _mapper.Map<EquipmentMovingViewModel>(equipmentMoving);
    }
}