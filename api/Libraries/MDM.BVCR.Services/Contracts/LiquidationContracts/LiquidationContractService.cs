using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Services.Contracts;
using MDM.BVCR.Services.Contracts.LiquidationContracts;
using MDM.BVCR.Core.Models.Storages;

namespace MDM.BVCR.Services.Contracts.LiquidationContracts;

public class LiquidationContractService : MDMBaseService, ILiquidationContractService
{
    private readonly IRepository<LiquidationContract> _repository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IRepository<LiquidationContractDetail> _liquidationContractDetailRepository;
    private readonly IRepository<ContractDetail> _contractDetailRepository;
    private readonly IRepository<PurchaseProposalFormDetail> _purchaseProposalFormDetailRepository;

    private readonly Guid _currentUserId;

    public LiquidationContractService(
        IRepository<LiquidationContract> repository,
        IRepository<Contract> contractRepository,
        IRepository<LiquidationContractDetail> liquidationContractDetailRepository,
        IRepository<ContractDetail> contractDetailRepository,
        IRepository<PurchaseProposalFormDetail> purchaseProposalFormDetailRepository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractRepository = contractRepository;
        _liquidationContractDetailRepository = liquidationContractDetailRepository;
        _contractDetailRepository = contractDetailRepository;
        _purchaseProposalFormDetailRepository = purchaseProposalFormDetailRepository;
        _currentUserId = GetCurrentUserId();
    }

    public IQueryable<LiquidationContractViewModel> GetAll()
    {
        var query = _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.Details.Where(d => !d.Delete))
            .Where(x => !x.Delete);
        return query.ProjectTo<LiquidationContractViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<LiquidationContract> Add(PostLiquidationContractViewModel model)
    {
        try
        {
            var contract = await _contractRepository.Queryable()
                .Include(c => c.Details)
                .FirstOrDefaultAsync(c => c.Id == model.ContractId && !c.Delete);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

            var data = _mapper.Map<PostLiquidationContractViewModel, LiquidationContract>(model);
            data.CreateDate = DateTime.Now;

            await _repository.AddAsync(data);
            await _repository.SaveNowAsync();

            // Xử lý Details nếu có
            if (model.Details != null && model.Details.Any())
            {
                // Validate tất cả ContractDetailId thuộc về Contract này
                var contractDetailIds = model.Details.Select(d => d.ContractDetailId).Distinct().ToList();
                var validContractDetails = contract.Details
                    .Where(cd => contractDetailIds.Contains(cd.Id) && !cd.Delete)
                    .Select(cd => cd.Id)
                    .ToList();

                if (validContractDetails.Count != contractDetailIds.Count)
                {
                    throw new Exception("Một hoặc nhiều chi tiết hợp đồng không tồn tại hoặc không thuộc về hợp đồng này.");
                }

                var details = model.Details.Select(item =>
                {
                    var detail = _mapper.Map<PostLiquidationContractDetailViewModel, LiquidationContractDetail>(item);
                    detail.Id = Guid.NewGuid();
                    detail.LiquidationContractId = data.Id;
                    detail.CreateDate = DateTime.Now;
                    return detail;
                }).ToList();

                await _liquidationContractDetailRepository.AddRangeAsync(details);
                await _liquidationContractDetailRepository.SaveNowAsync();
            }

            return data;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi lưu: " + ex.Message);
        }
    }
    public async Task<bool> Update(Guid id, PostLiquidationContractViewModel model)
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

            data = _mapper.Map(model, data);
            data.UpdateDate = DateTime.Now;

            // Xử lý Details
            if (model.Details != null)
            {
                // Validate tất cả ContractDetailId thuộc về Contract này
                var contractDetailIds = model.Details.Select(d => d.ContractDetailId).Distinct().ToList();
                var validContractDetails = data.Contract.Details
                    .Where(cd => contractDetailIds.Contains(cd.Id) && !cd.Delete)
                    .Select(cd => cd.Id)
                    .ToList();

                if (validContractDetails.Count != contractDetailIds.Count)
                {
                    throw new Exception("Một hoặc nhiều chi tiết hợp đồng không tồn tại hoặc không thuộc về hợp đồng này.");
                }

                var existingDetails = data.Details.Where(d => !d.Delete).ToList();

                // Tìm các detail đã tồn tại trong DB (có Id và khớp với Id trong model)
                var detailsToKeep = new HashSet<Guid>();
                var detailsToCreate = new List<LiquidationContractDetail>();
                var detailsToUpdate = new List<LiquidationContractDetail>();

                foreach (var item in model.Details)
                {
                    if (item.Id != null && item.Id != Guid.Empty)
                    {
                        // Detail có Id, kiểm tra xem có tồn tại trong DB không
                        var existingDetail = existingDetails.FirstOrDefault(d => d.Id == item.Id);
                        if (existingDetail != null)
                        {
                            // Cập nhật detail đã tồn tại
                            _mapper.Map(item, existingDetail);
                            existingDetail.UpdateDate = DateTime.Now;
                            detailsToUpdate.Add(existingDetail);
                            detailsToKeep.Add(existingDetail.Id);
                        }
                        else
                        {
                            // Id không tồn tại, tạo mới
                            var newDetail = _mapper.Map<PostLiquidationContractDetailViewModel, LiquidationContractDetail>(item);
                            newDetail.Id = Guid.NewGuid();
                            newDetail.LiquidationContractId = id;
                            newDetail.CreateDate = DateTime.Now;
                            detailsToCreate.Add(newDetail);
                        }
                    }
                    else
                    {
                        // Detail không có Id, tạo mới
                        var newDetail = _mapper.Map<PostLiquidationContractDetailViewModel, LiquidationContractDetail>(item);
                        newDetail.Id = Guid.NewGuid();
                        newDetail.LiquidationContractId = id;
                        newDetail.CreateDate = DateTime.Now;
                        detailsToCreate.Add(newDetail);
                    }
                }

                // Xóa mềm các detail trong DB không có trong danh sách nhận vào
                // Nếu một detail cũ không có Id trong detailsToKeep, nghĩa là nó đã bị xóa khỏi danh sách
                var detailsToDelete = existingDetails.Where(existing =>
                    !detailsToKeep.Contains(existing.Id)).ToList();

                if (detailsToDelete.Any())
                {
                    // Lấy danh sách ContractDetailId từ các LiquidationContractDetail bị xóa (TRƯỚC KHI set null)
                    var deletedContractDetailIds = detailsToDelete
                        .Where(d => d.ContractDetailId.HasValue)
                        .Select(d => d.ContractDetailId.Value)
                        .ToList();

                    // Lấy các ContractDetail tương ứng để lấy BiddingPackageDetailId
                    var deletedBiddingPackageDetailIds = new List<Guid>();
                    if (deletedContractDetailIds.Any())
                    {
                        var contractDetails = await _contractDetailRepository.Queryable()
                            .Where(cd => deletedContractDetailIds.Contains(cd.Id) && !cd.Delete)
                            .ToListAsync();

                        deletedBiddingPackageDetailIds = contractDetails
                            .Where(cd => cd.BiddingPackageDetailId != Guid.Empty)
                            .Select(cd => cd.BiddingPackageDetailId)
                            .Distinct()
                            .ToList();
                    }

                    // Set ContractDetailId = null và Delete = true cho các detail bị xóa
                    foreach (var detailToDelete in detailsToDelete)
                    {
                        detailToDelete.ContractDetailId = null;
                        detailToDelete.Delete = true;
                        detailToDelete.UpdateDate = DateTime.Now;
                        await _liquidationContractDetailRepository.UpdateAsync(detailToDelete);
                    }
                    await _liquidationContractDetailRepository.SaveNowAsync();

                    // Set BiddingPackageDetailId về null cho PurchaseProposalFormDetail liên quan
                    if (deletedBiddingPackageDetailIds.Any())
                    {
                        var purchaseProposalFormDetailsToUpdate = await _purchaseProposalFormDetailRepository.Queryable()
                            .Where(ppfd => ppfd.BiddingPackageDetailId.HasValue &&
                                         deletedBiddingPackageDetailIds.Contains(ppfd.BiddingPackageDetailId.Value) &&
                                         !ppfd.Delete)
                            .ToListAsync();

                        foreach (var purchaseProposalFormDetail in purchaseProposalFormDetailsToUpdate)
                        {
                            purchaseProposalFormDetail.BiddingPackageDetailId = null;
                            purchaseProposalFormDetail.UpdateDate = DateTime.Now;
                            purchaseProposalFormDetail.UpdatorId = _currentUserId;
                            await _purchaseProposalFormDetailRepository.UpdateAsync(purchaseProposalFormDetail);
                        }
                        await _purchaseProposalFormDetailRepository.SaveNowAsync();
                    }
                }

                // Cập nhật các detail đã tồn tại
                if (detailsToUpdate.Any())
                {
                    foreach (var detailToUpdate in detailsToUpdate)
                    {
                        await _liquidationContractDetailRepository.UpdateAsync(detailToUpdate);
                    }
                    await _liquidationContractDetailRepository.SaveNowAsync();
                }

                // Tạo mới các detail chưa tồn tại
                if (detailsToCreate.Any())
                {
                    await _liquidationContractDetailRepository.AddRangeAsync(detailsToCreate);
                    await _liquidationContractDetailRepository.SaveNowAsync();
                }
            }
            else
            {
                // Nếu model.Details là null hoặc rỗng, xóa mềm tất cả details hiện có
                var existingDetails = data.Details.Where(d => !d.Delete).ToList();

                // Lấy danh sách ContractDetailId từ các LiquidationContractDetail bị xóa (TRƯỚC KHI set null)
                var deletedContractDetailIds = existingDetails
                    .Where(d => d.ContractDetailId.HasValue)
                    .Select(d => d.ContractDetailId.Value)
                    .ToList();

                // Lấy các ContractDetail tương ứng để lấy BiddingPackageDetailId
                var deletedBiddingPackageDetailIds = new List<Guid>();
                if (deletedContractDetailIds.Any())
                {
                    var contractDetails = await _contractDetailRepository.Queryable()
                        .Where(cd => deletedContractDetailIds.Contains(cd.Id) && !cd.Delete)
                        .ToListAsync();

                    deletedBiddingPackageDetailIds = contractDetails
                        .Where(cd => cd.BiddingPackageDetailId != Guid.Empty)
                        .Select(cd => cd.BiddingPackageDetailId)
                        .Distinct()
                        .ToList();
                }

                // Set ContractDetailId = null và Delete = true cho các detail bị xóa
                foreach (var oldDetail in existingDetails)
                {
                    oldDetail.ContractDetailId = null;
                    oldDetail.Delete = true;
                    oldDetail.UpdateDate = DateTime.Now;
                    await _liquidationContractDetailRepository.UpdateAsync(oldDetail);
                }
                await _liquidationContractDetailRepository.SaveNowAsync();

                // Set BiddingPackageDetailId về null cho PurchaseProposalFormDetail liên quan
                if (deletedBiddingPackageDetailIds.Any())
                {
                    var purchaseProposalFormDetailsToUpdate = await _purchaseProposalFormDetailRepository.Queryable()
                        .Where(ppfd => ppfd.BiddingPackageDetailId.HasValue &&
                                     deletedBiddingPackageDetailIds.Contains(ppfd.BiddingPackageDetailId.Value) &&
                                     !ppfd.Delete)
                        .ToListAsync();

                    foreach (var purchaseProposalFormDetail in purchaseProposalFormDetailsToUpdate)
                    {
                        purchaseProposalFormDetail.BiddingPackageDetailId = null;
                        purchaseProposalFormDetail.UpdateDate = DateTime.Now;
                        purchaseProposalFormDetail.UpdatorId = _currentUserId;
                        await _purchaseProposalFormDetailRepository.UpdateAsync(purchaseProposalFormDetail);
                    }
                    await _purchaseProposalFormDetailRepository.SaveNowAsync();
                }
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
            var liquidationContract = await _repository.Queryable()
                .Include(x => x.Details)
                .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

            if (liquidationContract == null) return false;

            // Xóa mềm tất cả details
            var details = liquidationContract.Details.Where(d => !d.Delete).ToList();

            // Lấy danh sách ContractDetailId từ các LiquidationContractDetail bị xóa (TRƯỚC KHI set null)
            var deletedContractDetailIds = details
                .Where(d => d.ContractDetailId.HasValue)
                .Select(d => d.ContractDetailId.Value)
                .ToList();

            // Lấy các ContractDetail tương ứng để lấy BiddingPackageDetailId
            var deletedBiddingPackageDetailIds = new List<Guid>();
            if (deletedContractDetailIds.Any())
            {
                var contractDetails = await _contractDetailRepository.Queryable()
                    .Where(cd => deletedContractDetailIds.Contains(cd.Id) && !cd.Delete)
                    .ToListAsync();

                deletedBiddingPackageDetailIds = contractDetails
                    .Where(cd => cd.BiddingPackageDetailId != Guid.Empty)
                    .Select(cd => cd.BiddingPackageDetailId)
                    .Distinct()
                    .ToList();
            }

            // Set ContractDetailId = null và Delete = true cho các detail bị xóa
            foreach (var detail in details)
            {
                detail.ContractDetailId = null;
                detail.Delete = true;
                detail.UpdateDate = DateTime.Now;
                await _liquidationContractDetailRepository.UpdateAsync(detail);
            }
            await _liquidationContractDetailRepository.SaveNowAsync();

            // Set BiddingPackageDetailId về null cho PurchaseProposalFormDetail liên quan
            if (deletedBiddingPackageDetailIds.Any())
            {
                var purchaseProposalFormDetailsToUpdate = await _purchaseProposalFormDetailRepository.Queryable()
                    .Where(ppfd => ppfd.BiddingPackageDetailId.HasValue &&
                                 deletedBiddingPackageDetailIds.Contains(ppfd.BiddingPackageDetailId.Value) &&
                                 !ppfd.Delete)
                    .ToListAsync();

                foreach (var purchaseProposalFormDetail in purchaseProposalFormDetailsToUpdate)
                {
                    purchaseProposalFormDetail.BiddingPackageDetailId = null;
                    purchaseProposalFormDetail.UpdateDate = DateTime.Now;
                    purchaseProposalFormDetail.UpdatorId = _currentUserId;
                    await _purchaseProposalFormDetailRepository.UpdateAsync(purchaseProposalFormDetail);
                }
                await _purchaseProposalFormDetailRepository.SaveNowAsync();
            }

            liquidationContract.Delete = true;
            liquidationContract.UpdateDate = DateTime.Now;

            await _repository.UpdateAsync(liquidationContract);
            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }
    }
}