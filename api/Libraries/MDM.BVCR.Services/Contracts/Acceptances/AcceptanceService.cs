using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.ViewModels.Contracts.Acceptances;
using MDM.BVCR.Domain.PostViewModels.Contracts.Acceptances;

namespace MDM.BVCR.Services.Contracts.Acceptances;

public class AcceptanceService : MDMBaseService, IAcceptanceService
{
    private readonly IRepository<Acceptance> _repository;
    private readonly IRepository<AcceptanceDetail> _acceptanceDetailrepository;
    private readonly IRepository<Contract> _contractRepository;

    private readonly Guid _currentUserId;

    public AcceptanceService(
        IRepository<Acceptance> repository,
        IRepository<AcceptanceDetail> acceptanceDetailrepository,
        IRepository<Contract> contractRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractRepository = contractRepository;
        _acceptanceDetailrepository = acceptanceDetailrepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<AcceptanceViewModel>> GetAll()
    {
        var contracts = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.ContractDetail)
                    .ThenInclude(cd => cd.BiddingPackageDetail)
                        .ThenInclude(bpd => bpd.EquipmentGroup)
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.ContractDetail)
                    .ThenInclude(cd => cd.BiddingPackageDetail)
                        .ThenInclude(bpd => bpd.MaterialGroup)
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.ContractDetail)
                    .ThenInclude(cd => cd.BiddingPackageDetail)
                        .ThenInclude(bpd => bpd.ConsumableMaterialGroup)
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.ContractDetail)
                    .ThenInclude(cd => cd.BiddingPackageDetail)
                        .ThenInclude(bpd => bpd.ExpenseGroup)
            .Where(x => !x.Delete)
            .AsSplitQuery());
            
        return contracts.ProjectTo<AcceptanceViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<Acceptance> Add(PostAcceptanceViewModel model)
    {
        var details = new List<AcceptanceDetail>();
        try
        {
            var contract = await _contractRepository.FindAsync(model.ContractId);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

            var data = _mapper.Map<PostAcceptanceViewModel, Acceptance>(model);
            data.CreateDate = DateTime.Now;

            await _repository.AddAsync(data);
            await _repository.SaveNowAsync();

            if (model.AcceptanceDetails.Any())
            {
                var contractDetailIds = (await _acceptanceDetailrepository.QueryableAsNoTracking().Select(x => x.ContractDetailId).ToListAsync()).ToHashSet();

                foreach(var item in model.AcceptanceDetails)
                {
                    if (contractDetailIds.Contains(item.ContractDetailId))
                        throw new Exception("Thông tin hợp đồng đã tồn tại.");

                    var detail = new AcceptanceDetail
                    {
                        AcceptanceId = data.Id,
                        ContractDetailId = item.ContractDetailId,
                        Quantity = item.Quantity,
                        Note = item.Note,
                        CreateDate = DateTime.Now
                    };       
                    
                    details.Add(detail);
                }
                await _acceptanceDetailrepository.AddRangeAsync(details);
                await _acceptanceDetailrepository.SaveNowAsync();
            }
           
            return data;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi lưu: " + ex.Message);
        }
    }
    public async Task<bool> Update(Guid id, PostAcceptanceViewModel model)
    {
        try
        {
            var data = await _repository.Queryable()
                .Include(x => x.Details)
                .Include(x => x.Contract)
                    .ThenInclude(c => c.Details)
                .FirstOrDefaultAsync(x => !x.Delete && x.Id.Equals(id));
            if (data == null)
            {
                throw new Exception($"Không tìm thấy Id {id} trong hệ thống");
            }

            var contract = await _contractRepository.FindAsync(model.ContractId);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

            data = _mapper.Map(model, data);
            data.UpdateDate = DateTime.Now;

            // Xử lý AcceptanceDetails
            if (model.AcceptanceDetails != null && model.AcceptanceDetails.Any())
            {
                // Validate tất cả ContractDetailId thuộc về Contract này
                var contractDetailIds = model.AcceptanceDetails.Select(d => d.ContractDetailId).Distinct().ToList();
                var validContractDetails = data.Contract.Details
                    .Where(cd => contractDetailIds.Contains(cd.Id) && !cd.Delete)
                    .Select(cd => cd.Id)
                    .ToList();

                if (validContractDetails.Count != contractDetailIds.Count)
                {
                    throw new Exception("Một hoặc nhiều chi tiết hợp đồng không tồn tại hoặc không thuộc về hợp đồng này.");
                }

                // Lấy danh sách ContractDetailId đã có trong hệ thống (trừ của Acceptance này)
                var existingContractDetailIds = (await _acceptanceDetailrepository.QueryableAsNoTracking()
                    .Where(ad => ad.AcceptanceId != id && !ad.Delete)
                    .Select(ad => ad.ContractDetailId)
                    .ToListAsync())
                    .ToHashSet();

                var existingDetails = data.Details.Where(d => !d.Delete).ToList();
                var detailsToCreate = new List<AcceptanceDetail>();
                var detailsToUpdate = new List<AcceptanceDetail>();
                var detailsToKeep = new HashSet<Guid>();

                foreach (var item in model.AcceptanceDetails)
                {
                    // Check duplicate - không được trùng ContractDetailId với Acceptance khác
                    if (existingContractDetailIds.Contains(item.ContractDetailId))
                    {
                        throw new Exception("Thông tin hợp đồng đã tồn tại.");
                    }

                    // Tìm detail đã tồn tại trong Acceptance này (theo ContractDetailId)
                    var existingDetail = existingDetails.FirstOrDefault(d => d.ContractDetailId == item.ContractDetailId);
                    
                    if (existingDetail != null)
                    {
                        existingDetail.Quantity = item.Quantity;
                        existingDetail.Note = item.Note;
                        existingDetail.UpdateDate = DateTime.Now;
                        detailsToUpdate.Add(existingDetail);
                        detailsToKeep.Add(existingDetail.Id);
                    }
                    else
                    {
                        var newDetail = new AcceptanceDetail
                        {
                            Id = Guid.NewGuid(),
                            AcceptanceId = id,
                            ContractDetailId = item.ContractDetailId,
                            Quantity = item.Quantity,
                            Note = item.Note,
                            CreateDate = DateTime.Now
                        };
                        detailsToCreate.Add(newDetail);
                    }
                }

                // Xóa mềm các detail không có trong danh sách mới
                var detailsToDelete = existingDetails.Where(existing => !detailsToKeep.Contains(existing.Id)).ToList();
                if (detailsToDelete.Any())
                {
                    foreach (var detailToDelete in detailsToDelete)
                    {
                        detailToDelete.Delete = true;
                        detailToDelete.UpdateDate = DateTime.Now;
                    }
                }

                // Cập nhật các detail đã tồn tại
                if (detailsToUpdate.Any())
                {
                    foreach (var detailToUpdate in detailsToUpdate)
                    {
                        await _acceptanceDetailrepository.UpdateAsync(detailToUpdate);
                    }
                }

                // Tạo mới các detail
                if (detailsToCreate.Any())
                {
                    await _acceptanceDetailrepository.AddRangeAsync(detailsToCreate);
                }

                // Xóa mềm các detail
                if (detailsToDelete.Any())
                {
                    foreach (var detailToDelete in detailsToDelete)
                    {
                        await _acceptanceDetailrepository.UpdateAsync(detailToDelete);
                    }
                }

                await _acceptanceDetailrepository.SaveNowAsync();
            }
            else
            {
                // Nếu model.AcceptanceDetails là null hoặc rỗng, xóa mềm tất cả details hiện có
                var existingDetails = data.Details.Where(d => !d.Delete).ToList();
                foreach (var detail in existingDetails)
                {
                    detail.Delete = true;
                    detail.UpdateDate = DateTime.Now;
                    await _acceptanceDetailrepository.UpdateAsync(detail);
                }
                await _acceptanceDetailrepository.SaveNowAsync();
            }

            await _repository.UpdateAsync(data);
            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi cập nhật: " + ex.Message);
        }
    }

    public async Task<bool> Delete(Guid id)
    {
        try
        {
            var Acceptance = await _repository.FindAsync(id);
            if (Acceptance == null) return false;
            Acceptance.Delete = true;
            Acceptance.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}