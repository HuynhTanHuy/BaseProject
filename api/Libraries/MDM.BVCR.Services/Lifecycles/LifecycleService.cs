using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MDM.BVCR.Services.Lifecycles;

public class LifecycleService : MDMBaseService, ILifecycleService
{
    private readonly IRepository<ApplicationUser> _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IRepository<WarrantyHit> _warrantyHitRepository;
    private readonly IRepository<MaintenanceHit> _maintenanceHitRepository;
    private readonly IRepository<RepairHit> _repairHitRepository;
    private readonly IRepository<InspectionHit> _inspectionHitRepository;
    private readonly IRepository<RepairRequest> _repairRequestRepository;
    private readonly IRepository<RepairPlanning> _repairPlanningRepository;
    private readonly IRepository<EquipmentMoving> _equipmentMovingRepository;
    private readonly IMapper _mapper;

    public LifecycleService(
        IRepository<ApplicationUser> userRepository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<WarrantyHit> warrantyHitRepository,
        IRepository<MaintenanceHit> maintenanceHitRepository,
        IRepository<RepairHit> repairHitRepository,
        IRepository<InspectionHit> inspectionHitRepository,
        IRepository<RepairRequest> repairRequestRepository,
        IRepository<RepairPlanning> repairPlanningRepository,
        IRepository<EquipmentMoving> equipmentMovingRepository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
        _warrantyHitRepository = warrantyHitRepository;
        _maintenanceHitRepository = maintenanceHitRepository;
        _repairHitRepository = repairHitRepository;
        _inspectionHitRepository = inspectionHitRepository;
        _repairRequestRepository = repairRequestRepository;
        _repairPlanningRepository = repairPlanningRepository;
        _equipmentMovingRepository = equipmentMovingRepository;
        _mapper = mapper;
    }
    public async Task<IQueryable<LifecycleViewModel>> GetAll(Guid id)
    {
        var warrantyHitList = await _warrantyHitRepository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.WarrantyUnit.CurrentUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete && x.EquipmentId == id)
            .ToListAsync();
        var warrantyHits = _mapper.Map<List<WarrantyHit>, List<LifecycleViewModel>>(warrantyHitList);
        
        var maintenanceHitList = await _maintenanceHitRepository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.MaintenanceUnit.CurrentUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete && x.EquipmentId == id)
            .ToListAsync();
        var maintenanceHits = _mapper.Map<List<MaintenanceHit>, List<LifecycleViewModel>>(maintenanceHitList);
        
        var repairHitList = await _repairHitRepository.QueryableAsNoTracking()
            .Include(x => x.RepairUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete && x.EquipmentId == id)
            .ToListAsync();
        var repairHits = _mapper.Map<List<RepairHit>, List<LifecycleViewModel>>(repairHitList);
        
        var inspectionHitList = await _inspectionHitRepository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.InspectionUnit.CurrentUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete && x.EquipmentId == id)
            .ToListAsync();
        var inspectionHits = _mapper.Map<List<InspectionHit>, List<LifecycleViewModel>>(inspectionHitList);

        return warrantyHits.Concat(maintenanceHits).Concat(repairHits).Concat(inspectionHits).AsQueryable();
    }
    public async Task<IQueryable<RepairGeneralViewModel>> GetRepair(Guid id)
    {
        
        var repairRequestEntity = await _repairRequestRepository.QueryableAsNoTracking()
            .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(x => x.UploadFile)
            .Include(x => x.CreationStaff).ThenInclude(x => x.Department)
            .Include(x => x.Receiver)
            .Include(x => x.ReviewApprover)
            .Include(x => x.Assigner)
            .Include(x => x.SurveyEngineer)
            .Include(x =>x.Survey1Engineer)
            .Include(x => x.Survey2Engineer)
            .Include(x => x.Files).ThenInclude(y => y.UploadFile).ThenInclude(x => x.Creator)
            .FirstOrDefaultAsync(x => !x.Delete && x.Id == id);
        if (repairRequestEntity == null)
            throw new KeyNotFoundException("Không tìm thấy yêu cầu sửa chữa");

        var repairRequestViewModel = _mapper.Map<RepairRequestViewModel>(repairRequestEntity);

        var repairPlanningEntity = await _repairPlanningRepository.QueryableAsNoTracking()
            .Include(x => x.Approver)
            .Include(x => x.Materials).ThenInclude(y => y.Material)
            .Where(x => !x.Delete && x.RepairRequestId == id)
            .ToListAsync();

        var repairPlanningViewModel = _mapper.Map<List<RepairPlanningViewModel>>(repairPlanningEntity);

        var equipmentMovingEntity = await _equipmentMovingRepository.QueryableAsNoTracking()
            .Include(x => x.DeliveredEngineer)
            .Include(x => x.DeliveredDepartment)
            .Include(x => x.ReceivedEngineer)
            .Include(x => x.ReceivedDepartment)
            .FirstOrDefaultAsync(x => !x.Delete && x.RepairRequestId == id);

        var equipmentMovingViewModel = _mapper.Map<EquipmentMovingViewModel>(equipmentMovingEntity);

        var repairHitEntity = await _repairHitRepository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.RepairUnit)
            .Include(x => x.SupervisingEngineer)
            .Include(x => x.DepartmentStaff)
            .Where(x => !x.Delete && x.RepairRequestId == id)
            .ToListAsync();

        var repairHitViewModel = _mapper.Map<List<RepairHitViewModel>>(repairHitEntity);
        var currentRoles = GetRolesOfCurrentUser();
        var repairButton = GetVisibleRepairButtons(currentRoles, repairRequestEntity.Status, repairRequestEntity?.Review, repairPlanningEntity?.LastOrDefault()?.Status, repairPlanningEntity?.LastOrDefault()?.Solution);

        var result = new RepairGeneralViewModel
        {
            RepairButton = repairButton.ToString(),
            RepairRequest = repairRequestViewModel,
            RepairPlannings = repairPlanningViewModel,
            EquipmentMoving = equipmentMovingViewModel,
            RepairHits = repairHitViewModel
        };
        return new List<RepairGeneralViewModel> { result }.AsQueryable();
    }
    public RepairButton GetVisibleRepairButtons(string[] currentRoles,
        RepairRequestStatus status, RepairRequestReview? review, RepairPlanningStatus? repairPlanningStatus, RepairPlannningSolution? repairPlannningSolution)
    {
        if (status == RepairRequestStatus.Status1)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng") || currentRoles.Contains("Lãnh đạo"))
            { return RepairButton.Button4; }
            else if(currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status2)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Tổ trưởng") || currentRoles.Contains("Lãnh đạo"))
            { return RepairButton.Button5; }
            else if (currentRoles.Contains("Kỹ sư"))
            { return RepairButton.Button6; }
            else if (currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status3)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư"))
            { return RepairButton.Button7; }
            else if (currentRoles.Contains("Tổ trưởng") || currentRoles.Contains("Lãnh đạo") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status4)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Tổ trưởng") || currentRoles.Contains("Lãnh đạo"))
            { return RepairButton.Button8; }
            else if (currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status13)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư"))
            {
                if(review == RepairRequestReview.Review1) { return RepairButton.Button11; }
                else if (review == RepairRequestReview.Review2) { return RepairButton.Button10; }
                else if (review == RepairRequestReview.Review3) { return RepairButton.Button16; }
                else if (review == RepairRequestReview.Review4) { return RepairButton.Button9; ; }
                else if (review == RepairRequestReview.Review5) { return RepairButton.Button9; ; }
                return RepairButton.Button1;
            }
            else if (currentRoles.Contains("Tổ trưởng") || currentRoles.Contains("Lãnh đạo") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status14)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư"))
            { return RepairButton.Button7; }
            else if (currentRoles.Contains("Tổ trưởng") || currentRoles.Contains("Lãnh đạo") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status5)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng"))
            { return RepairButton.Button7; }
            else if (currentRoles.Contains("Lãnh đạo") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status11)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng"))
            { return RepairButton.Button7; }
            else if (currentRoles.Contains("Lãnh đạo") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status12)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng"))
            { return RepairButton.Button12; }
            else if (currentRoles.Contains("Lãnh đạo"))
            { return RepairButton.Button1; }
            else if (currentRoles.Contains("Khoa"))
            { return RepairButton.Button3; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status6)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng"))
            {
                if (repairPlanningStatus == RepairPlanningStatus.NotApproved && repairPlannningSolution == RepairPlannningSolution.Solution1)
                { return RepairButton.Button10; }
                return RepairButton.Button1;
            }
            else if (currentRoles.Contains("Lãnh đạo"))
            { return RepairButton.Button13; }
            else if (currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status7)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng"))
            { return RepairButton.Button14; }
            else if (currentRoles.Contains("Lãnh đạo") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status8)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng"))
            { return RepairButton.Button11; }
            else if (currentRoles.Contains("Lãnh đạo") || currentRoles.Contains("Khoa"))
            { return RepairButton.Button1; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status9)
        {
            if (currentRoles.Contains("Admin") || currentRoles.Contains("Kỹ sư") || currentRoles.Contains("Tổ trưởng"))
            { return RepairButton.Button15; }
            else if (currentRoles.Contains("Lãnh đạo"))
            { return RepairButton.Button1; }
            else if (currentRoles.Contains("Khoa"))
            { return RepairButton.Button3; }
            return RepairButton.Button1;
        }
        else if (status == RepairRequestStatus.Status10 || status == RepairRequestStatus.Status15 || status == RepairRequestStatus.Status16)
        {
            { return RepairButton.Button1; }
        }
        else
        {
            throw new Exception("Không tìm thấy nút phù hợp");
        }    
    }

    private string[] GetRolesOfCurrentUser()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null || httpContext.User == null)
            throw new Exception("Người dùng không xác định.");

        var roles = httpContext.User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToArray();

        return roles;
    }

}