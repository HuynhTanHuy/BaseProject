using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Quartz.Util;

namespace MDM.BVCR.Services.Lifecycles.RepairPlannings;

public class RepairPlanningService : MDMBaseService, IRepairPlanningService
{
    private readonly Guid _currentUserId;

    private readonly IRepository<RepairPlanning> _repository;
    private readonly IRepository<RepairRequest> _repairRequestRepository;

    public RepairPlanningService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<RepairPlanning> repository,
        IRepository<RepairRequest> repairRequestRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _currentUserId = GetCurrentUserId();
        _repository = repository;
        _repairRequestRepository = repairRequestRepository;
    }

    public async Task<IQueryable<RepairPlanningViewModel>> GetAll()
    {
        var repairPlannings = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Approver).Include(x=>x.Materials).ThenInclude(y=>y.Material)
            .Where(x => !x.Delete));

        return repairPlannings.ProjectTo<RepairPlanningViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<RepairPlanningViewModel> Add(PostRepairPlanningViewModel model)
    {
        string datePart = DateTime.Now.ToString("yyMMdd");
        var lastEntry = _repository.QueryableAsNoTracking().Where(x => x.Code.StartsWith($"DTVT.{datePart}")).OrderByDescending(x => x.Code).FirstOrDefault();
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
        string newCode = $"DTVT.{datePart}.{nextNumber:D4}";
        

        //var existCode = _repository.QueryableAsNoTracking().Any(x => x.Code.ToLower() == model.Code.ToLower());
        //if (existCode)
        //{
        //    throw new Exception($"Mã dư trù vật tư sửa chữa {model.Code} đã tồn tại trong hệ thống!");
        //}

        //var existName = _repository.QueryableAsNoTracking().Any(x => x.Name.ToLower() == model.Name.ToLower());
        //if (existName)
        //{
        //    throw new Exception($"Tên dư trù vật tư sửa chữa {model.Name} đã tồn tại trong hệ thống!");
        //}

        var repairRequest = await _repairRequestRepository.FindAsync(model.RepairRequestId);
        if (repairRequest == null || repairRequest.Delete)
        {
            throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống!");
        }

        if (repairRequest.Status == RepairRequestStatus.Status10)
        {
            throw new Exception($"Yêu cầu sửa chữa đã hoàn thành, không được dự trù vật tư!");
        }

        repairRequest.Status = RepairRequestStatus.Status6;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;
        await _repairRequestRepository.UpdateAsync(repairRequest);

        var newData = _mapper.Map<PostRepairPlanningViewModel, RepairPlanning>(model);
        newData.Code = newCode;
        newData.Name = $"Dự trù vật tư của YCSC {newCode}";
        newData.CreatorId = _currentUserId;

        foreach (var item in newData.Materials)
        {
            item.RepairPlanningId = newData.Id;
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        var result = _mapper.Map<RepairPlanningViewModel>(newData);
        return result;
    }

    public async Task<RepairPlanningViewModel> Approve(Guid id, ApproveRepairPlanningViewModel model)
    {
        var repairPlanning = await  _repository.QueryableAsNoTracking()
            .Include(x => x.Approver).Include(x => x.Materials).ThenInclude(y => y.Material)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairPlanning == null) throw new Exception("Không tìm thấy dữ liệu");
        if ( repairPlanning.Delete==false && repairPlanning.Status == RepairPlanningStatus.Approved)
            throw new Exception("Dự trù vật tư: " + repairPlanning.Status.GetDescription() + ". Không thể duyệt tiếp!");
        var repairRequest = await _repairRequestRepository.FindAsync(repairPlanning.RepairRequestId);
        if (repairRequest == null || repairRequest.Delete)
        {
            throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống!");
        }

        if (repairRequest.Status == RepairRequestStatus.Status10)
        {
            throw new Exception("Yêu cầu sửa chữa đã hoàn thành, không được dự trù vật tư!");
        }

        repairPlanning.ApproverId = model.ApproverId;
        repairPlanning.ApprovalDate = model.ApprovalDate;
        if (!model.IsApproved.HasValue)
        {
            throw new Exception("Vui lòng chọn duyệt/Không duyệt");
        }
        else if(model.IsApproved==false)
        {
            repairPlanning.RejectReason = model.RejectReason;
            repairPlanning.Status = RepairPlanningStatus.NotApproved;
        }
        else if (model.IsApproved == true)
        {
            repairPlanning.Status = RepairPlanningStatus.Approved;
        }

        repairPlanning.Solution = model.Solution;
        if (model.Solution != null)
        {
            repairRequest.Status = model.Solution switch
            {
                RepairPlannningSolution.Solution2 or RepairPlannningSolution.Solution3 => RepairRequestStatus
                    .Status10,
                _ => repairRequest.Status
            };
        }
        else
        {
            if (repairPlanning.Status == RepairPlanningStatus.Approved)
            {
                repairRequest.Status = RepairRequestStatus.Status7;
            }
        }

        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;

        repairPlanning.UpdateDate = DateTime.Now;
        repairPlanning.UpdatorId = _currentUserId;

        await _repairRequestRepository.UpdateAsync(repairRequest);
        await _repository.UpdateAsync(repairPlanning);
        await _repository.SaveNowAsync();
        var result = _mapper.Map<RepairPlanningViewModel>(repairPlanning);
        return result;
    }

    public async Task<RepairPlanningViewModel> CreatedPurchaseProfile(Guid id)
    {
        var repairPlanning = await _repository.QueryableAsNoTracking()
            .Include(x => x.Approver).Include(x => x.Materials).ThenInclude(y => y.Material)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairPlanning == null || repairPlanning.Delete) throw new Exception("Không tìm thấy dữ liệu");
        repairPlanning.PurchaseProfileCreated = true;
        repairPlanning.UpdateDate = DateTime.Now;
        repairPlanning.UpdatorId = _currentUserId;

        var repairRequest = await _repairRequestRepository.FindAsync(repairPlanning.RepairRequestId);
        if (repairRequest == null || repairRequest.Delete)
        {
            throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống!");
        }

        if (repairRequest.Status == RepairRequestStatus.Status10)
        {
            throw new Exception($"Yêu cầu sửa chữa đã hoàn thành, không được dự trù vật tư!");
        }

        repairRequest.Status = RepairRequestStatus.Status8;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;

        await _repairRequestRepository.UpdateAsync(repairRequest);
        await _repository.UpdateAsync(repairPlanning);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairPlanningViewModel>(repairPlanning);

    }

    public async Task<RepairPlanningViewModel> Delete(Guid id)
    {
        var repairPlanning = await _repository.QueryableAsNoTracking()
            .Include(x => x.Approver).Include(x => x.Materials).ThenInclude(y => y.Material)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (repairPlanning is not { Status: RepairPlanningStatus.NotYetApproved }) throw new Exception("Không tìm thấy dữ liệu");
        repairPlanning.Delete = true;
        repairPlanning.DeleteDate = DateTime.Now;
        repairPlanning.DeletorId = _currentUserId;

        await _repository.UpdateAsync(repairPlanning);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairPlanningViewModel>(repairPlanning);
    }
}