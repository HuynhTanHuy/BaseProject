using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Storages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace MDM.BVCR.Services.Storages.PurchaseProposalForms;

public class PurchaseProposalFormService : MDMBaseService, IPurchaseProposalFormService
{
    private readonly IRepository<PurchaseProposalForm> _repository;
    private readonly IRepository<PurchaseProposalFormDetail> _repositoryPurchaseProposalFormDetail;
    private readonly Guid _currentUserId;

    public PurchaseProposalFormService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<PurchaseProposalForm> repository,
        IRepository<PurchaseProposalFormDetail> repositoryPurchaseProposalFormDetail) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _repositoryPurchaseProposalFormDetail = repositoryPurchaseProposalFormDetail;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<PurchaseProposalFormViewModel>> GetAll()
    {
        var forms = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Department)
            .Include(x => x.ProposalStaff)
            .Include(x => x.ApprovalStaff)
            .Include(x => x.ApprovalProfileStaff)
            .Include(x =>x.Engineer)
            .Include(x => x.GroupLeader)
            .Include(x => x.Details)
            .Where(x => !x.Delete));

        return forms.ProjectTo<PurchaseProposalFormViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<PurchaseProposalForm> Add(PostPurchaseProposalFormViewModel model)
    {
        if (model.Details == null || !model.Details.Any())
        {
            throw new Exception("Phiếu đề nghị phải có ít nhất 1 dòng chi tiết.");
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
        string newCode = $"DNMS.{datePart}.{nextNumber:D4}";

        var existNumber = _repository.QueryableAsNoTracking().Any(x => x.Number.ToLower() == model.Number.ToLower());
        if (existNumber)
        {
            throw new Exception($"Số chứng từ đề nghị mua sắm {model.Number} đã tồn tại trong hệ thống!");
        }

        var newData = _mapper.Map<PostPurchaseProposalFormViewModel, PurchaseProposalForm>(model);
        newData.Code = newCode;
        newData.Status = PurchaseProposalFormStatus.Status1;
        newData.CreatorId = _currentUserId;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();

        var details = model.Details.Select(x => new PurchaseProposalFormDetail
        {
            PurchaseProposalFormId = newData.Id,
            EquipmentGroupId = x.EquipmentGroupId,
            MaterialGroupId = x.MaterialGroupId,
            ConsumableMaterialGroupId = x.ConsumableMaterialGroupId,
            ExpenseGroupId = x.ExpenseGroupId,
            Quantity = x.Quantity,
            Brand = x.Brand,
            Origin = x.Origin,
            Manufacturer = x.Manufacturer,
            TechnicalDescription = x.TechnicalDescription,
            CreatorId = _currentUserId,
            CreateDate = DateTime.Now
        }).ToList();

        await _repositoryPurchaseProposalFormDetail.AddRangeAsync(details);
        await _repository.SaveNowAsync();

        return newData;
    }

    public async Task<bool> Update(Guid id, PostPurchaseProposalFormViewModel model)
    {
        var existNumber = _repository.QueryableAsNoTracking().Any(x => x.Id != id && x.Number.ToLower() == model.Number.ToLower());
        if (existNumber)
        {
            throw new Exception($"Số chứng từ đề nghị mua sắm {model.Number} đã tồn tại trong hệ thống!");
        }

        var form = await _repository.FindAsync(id);
        if (form is not { Delete: false }) return false;
        form = _mapper.Map(model, form);
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var form = await _repository.FindAsync(id);
        if (form is not { Status: PurchaseProposalFormStatus.Status1 })
        {
            throw new Exception("Đề nghị mua sắm id: " + form.Code + " đang ở trạng thái: " + form.Status.GetDescription() + " không tồn tại trong hệ thống!");
        }        ;
        form.Delete = true;
        form.DeleteDate = DateTime.Now;
        form.DeletorId = _currentUserId;

        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> TTBYTApprove(Guid id, UpdatePurchaseProposalFormStatusViewModel model)
    {
        var form = await _repository.FindAsync(id);
        if (form == null)
        {
            throw new Exception("Đề nghị mua sắm id: " + form.Code + " không tồn tại trong hệ thống!");
        }

        if (form != null && form.Status > PurchaseProposalFormStatus.Status3)
        {
            throw new Exception("Đề nghị mua sắm ở trạng thái: " + form.Status.GetDescription() + ". Không thể duyệt lại!");
        }
        form.Status = model.Status;
        form.ApprovalStaffId = model.StaffId;

        try
        {
            List<string> rejectReason = new List<string>();
            if (!string.IsNullOrEmpty(form.RejectedProposalReason))
            {
                try
                {
                    rejectReason = JsonSerializer.Deserialize<List<string>>(form.RejectedProposalReason) ?? new List<string>();
                }
                catch (JsonException)
                {
                    rejectReason = new List<string>();
                }
            }
            if (!string.IsNullOrEmpty(model.Reason))
            {
                rejectReason.Add(model.Reason);
            }
            form.RejectedProposalReason = JsonSerializer.Serialize(rejectReason,
            new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi xử lý RejectedProposalReason: {ex.Message}");
        }
        form.DepartmentLeaderApprovedDate = model.Date;
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> HospitalLeaderApprove(Guid id, UpdatePurchaseProposalFormStatusViewModel model)
    {
        var form = await _repository.FindAsync(id);
        if (form == null)
        {
            throw new Exception("Đề nghị mua sắm id: " + id + " không tồn tại trong hệ thống!");
        }

        if (form != null && form.Status > PurchaseProposalFormStatus.Status5)
        {
            throw new Exception("Đề nghị mua sắm ở trạng thái: " + form.Status.GetDescription() + ". Không thể duyệt lại!");
        }
        form.Status = model.Status;
        List<string> rejectReason = new List<string>();
        if (!string.IsNullOrEmpty(form.RejectedProposalReason))
        {
            try
            {
                rejectReason = JsonSerializer.Deserialize<List<string>>(form.RejectedProposalReason) ?? new List<string>();
            }
            catch (JsonException)
            {
                rejectReason = new List<string>();
            }
        }
        if (!string.IsNullOrEmpty(model.Reason))
        {
            rejectReason.Add(model.Reason);
        }
        form.RejectedProposalReason = JsonSerializer.Serialize(rejectReason,
        new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        form.HospitalLeaderApprovedDate = model.Date;
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> Assign(Guid id, Guid staffId)
    {
        var form = await _repository.FindAsync(id);
        if (form == null)
        {
            throw new Exception("Đề nghị mua sắm id: " + id + " không tồn tại trong hệ thống!");
        }

        if (form != null && form.Status > PurchaseProposalFormStatus.Status6)
        {
            throw new Exception("Đề nghị mua sắm ở trạng thái: " + form.Status.GetDescription() + ". Không thể phân công lại!");
        }

        form.Status = PurchaseProposalFormStatus.Status6;
        form.EngineerId = staffId;
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> TTKTApproveDocument(Guid id, UpdatePurchaseProposalFormStatusViewModel model)
    {
        var form = await _repository.FindAsync(id);
        if (form == null)
        {
            throw new Exception("Đề nghị mua sắm id: " + id + " không tồn tại trong hệ thống!");
        }

        if (form != null && form.Status > PurchaseProposalFormStatus.Status8)
        {
            throw new Exception("Đề nghị mua sắm ở trạng thái: " + form.Status.GetDescription() + ". Không thể duyệt lại!");
        }

        form.Status = model.Status;
        form.GroupLeaderId = model.StaffId;
        form.DepartmentLeaderApprovedDate = model.Date;
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> TTBYTLeaderApproveDocument(Guid id, UpdatePurchaseProposalFormStatusViewModel model)
    {
        var form = await _repository.FindAsync(id);
        if (form == null)
        {
            throw new Exception("Đề nghị mua sắm id: " + id + " không tồn tại trong hệ thống!");
        }

        if (form != null && form.Status > PurchaseProposalFormStatus.Status10)
        {
            throw new Exception("Đề nghị mua sắm ở trạng thái: " + form.Status.GetDescription() + ". Không thể duyệt lại!");
        }

        form.Status = model.Status;
        List<string> rejectReason = new List<string>();
        if (!string.IsNullOrEmpty(form.RejectedProfileReason))
        {
            try
            {
                rejectReason = JsonSerializer.Deserialize<List<string>>(form.RejectedProfileReason) ?? new List<string>();
            }
            catch (JsonException)
            {
                rejectReason = new List<string>();
            }
        }
        if (!string.IsNullOrEmpty(model.Reason))
        {
            rejectReason.Add(model.Reason);
        }
        form.RejectedProfileReason = JsonSerializer.Serialize(rejectReason,
        new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        form.ApprovalProfileStaffId = model.StaffId;
        form.DepartmentLeaderApprovedProfileDate = model.Date;
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> HospitalLeaderApproveDocument(Guid id, UpdatePurchaseProposalFormStatusViewModel model)
    {
        var form = await _repository.FindAsync(id);
        if (form == null)
        {
            throw new Exception("Đề nghị mua sắm id: " + id + " không tồn tại trong hệ thống!");
        }

        if (form != null && form.Status > PurchaseProposalFormStatus.Status12)
        {
            throw new Exception("Đề nghị mua sắm ở trạng thái: " + form.Status.GetDescription() + ". Không thể duyệt lại!");
        }

        form.Status = model.Status;
        List<string> rejectReason = new List<string>();
        if (!string.IsNullOrEmpty(form.RejectedProfileReason))
        {
            try
            {
                rejectReason = JsonSerializer.Deserialize<List<string>>(form.RejectedProfileReason) ?? new List<string>();
            }
            catch (JsonException)
            {
                rejectReason = new List<string>();
            }
        }
        if (!string.IsNullOrEmpty(model.Reason))
        {
            rejectReason.Add(model.Reason);
        }
        form.RejectedProfileReason = JsonSerializer.Serialize(rejectReason,
        new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
        form.HospitalLeaderApprovedProfileDate = model.Date;
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<bool> UpdateBiddingContractStatus(Guid id, PurchaseProposalFormStatus status)
    {
        var form = await _repository.FindAsync(id);
        if (form == null)
        {
            throw new Exception("Đề nghị mua sắm id: " + id + " không tồn tại trong hệ thống!");
        }

        if (form != null && form.Status == PurchaseProposalFormStatus.Status11)
        {
            throw new Exception("Đề nghị mua sắm ở trạng thái: " + form.Status.GetDescription() + ". Không thể duyệt lại!");
        }
        form.Status = status;
        form.UpdateDate = DateTime.Now;
        form.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(form);
        await _repository.SaveNowAsync();

        return true;
    }
}