using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.BiddingPackages;
using MDM.BVCR.Domain.ViewModels.BiddingPackages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.BiddingPackages;

public class BiddingPackageService : MDMBaseService, IBiddingPackageService
{
    private readonly IRepository<BiddingPackage> _repository;
    private readonly IRepository<BiddingPackageDetail> _detailRepository;
    private readonly IRepository<PlanningMaterial> _planningMaterialRepository;
    private readonly IRepository<PurchaseProposalFormDetail> _purchaseProposalFormDetailRepository;
    private readonly Guid _currentUserId;

    public BiddingPackageService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<BiddingPackage> repository,
        IRepository<BiddingPackageDetail> detailRepository,
        IRepository<PlanningMaterial> planningMaterialRepository,
        IRepository<PurchaseProposalFormDetail> purchaseProposalFormDetailRepository,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _detailRepository = detailRepository;
        _planningMaterialRepository = planningMaterialRepository;
        _purchaseProposalFormDetailRepository = purchaseProposalFormDetailRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<BiddingPackageViewModel>> GetAll()
    {
        var biddingPackages = _repository.QueryableAsNoTracking()
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.EquipmentGroup)
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.MaterialGroup)
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.ConsumableMaterialGroup)
            .Include(x => x.Details.Where(d => !d.Delete))
                .ThenInclude(d => d.ExpenseGroup)
            .Where(x => !x.Delete)
            .AsSplitQuery();

        var biddingPackageList = await biddingPackages
            .ProjectTo<BiddingPackageViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();

        var detailIds = biddingPackageList
            .SelectMany(bp => bp.Details?.Select(d => d.Id) ?? Enumerable.Empty<Guid>())
            .Distinct()
            .ToList();

        if (detailIds.Any())
        {
            var planningMaterials = await _planningMaterialRepository.QueryableAsNoTracking()
                .Where(pm => pm.BiddingPackageDetailId.HasValue && 
                            detailIds.Contains(pm.BiddingPackageDetailId.Value) && 
                            !pm.Delete)
                .Select(pm => new
                {
                    pm.Id,
                    pm.BiddingPackageDetailId,
                    MaterialName = pm.Material != null ? pm.Material.Name : null
                })
                .ToListAsync();

            var planningMaterialDict = planningMaterials
                .GroupBy(pm => pm.BiddingPackageDetailId.Value)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var bp in biddingPackageList)
            {
                foreach (var detail in bp.Details ?? Enumerable.Empty<BiddingPackageDetailViewModel>())
                {
                    if (planningMaterialDict.TryGetValue(detail.Id, out var pm))
                    {
                        detail.PlanningMaterialId = pm.Id;
                        detail.MaterialName = pm.MaterialName;
                    }
                }
            }
        }

        return biddingPackageList.AsQueryable();
    }

    public async Task<BiddingPackageViewModel> GetById(Guid id)
    {
        var biddingPackageQuery = _repository.QueryableAsNoTracking()
            .Include(x => x.Details)
                .ThenInclude(d => d.EquipmentGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.MaterialGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.ConsumableMaterialGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.ExpenseGroup)
            .Where(x => !x.Delete && x.Id == id);

        var biddingPackageViewModel = await biddingPackageQuery
            .ProjectTo<BiddingPackageViewModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (biddingPackageViewModel == null)
        {
            return null;
        }

        // Load PlanningMaterial cho Details của riêng BiddingPackage này
        if (biddingPackageViewModel.Details != null && biddingPackageViewModel.Details.Any())
        {
            var detailIds = biddingPackageViewModel.Details.Select(d => d.Id).ToList();

            var planningMaterials = await _planningMaterialRepository.QueryableAsNoTracking()
                .Include(pm => pm.Material)
                .Where(pm => pm.BiddingPackageDetailId.HasValue &&
                             detailIds.Contains(pm.BiddingPackageDetailId.Value) &&
                             !pm.Delete)
                .ToListAsync();

            var planningMaterialDict = planningMaterials
                .GroupBy(pm => pm.BiddingPackageDetailId.Value)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var detail in biddingPackageViewModel.Details)
            {
                if (planningMaterialDict.TryGetValue(detail.Id, out var planningMaterial))
                {
                    detail.PlanningMaterialId = planningMaterial.Id;
                    detail.MaterialName = planningMaterial.Material != null ? planningMaterial.Material.Name : null;
                }
            }
        }

        return biddingPackageViewModel;
    }

    public async Task<BiddingPackageViewModel> Add(PostBiddingPackageViewModel model)
    {
        var newData = _mapper.Map<PostBiddingPackageViewModel, BiddingPackage>(model);
        newData.CreatorId = _currentUserId;
        newData.CreateDate = DateTime.Now;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();

        // Xử lý Details nếu có - nhận list object được truyền vào
        List<BiddingPackageDetail> details = null;
        if (model.Details != null && model.Details.Any())
        {
            details = model.Details.Select(item =>
            {
                var detail = _mapper.Map<PostBiddingPackageDetailViewModel, BiddingPackageDetail>(item);
                detail.Id = Guid.NewGuid();
                detail.BiddingPackageId = newData.Id;
                detail.CreatorId = _currentUserId;
                detail.CreateDate = DateTime.Now;
                return detail;
            }).ToList();

            // Thêm tất cả Details vào repository
            await _detailRepository.AddRangeAsync(details);
            await _detailRepository.SaveNowAsync();
        }

        // Xử lý PlanningMaterial nếu có
        if (model.Details != null && model.Details.Any() && details != null)
        {
            var planningMaterialUpdates = new List<(Guid PlanningMaterialId, Guid BiddingPackageDetailId)>();

            for (int i = 0; i < model.Details.Count && i < details.Count; i++)
            {
                var detailItem = model.Details[i];
                var detail = details[i];

                if (detailItem.PlanningMaterialId.HasValue && detailItem.PlanningMaterialId != Guid.Empty)
                {
                    planningMaterialUpdates.Add((detailItem.PlanningMaterialId.Value, detail.Id));
                }
            }

            // Xử lý tất cả PlanningMaterial cùng lúc
            foreach (var (planningMaterialId, biddingPackageDetailId) in planningMaterialUpdates)
            {
                var planningMaterial = await _planningMaterialRepository.FindAsync(planningMaterialId);
                if (planningMaterial != null && !planningMaterial.Delete)
                {
                    planningMaterial.BiddingPackageDetailId = biddingPackageDetailId;
                    planningMaterial.UpdateDate = DateTime.Now;
                    await _planningMaterialRepository.UpdateAsync(planningMaterial);
                }
            }
            await _planningMaterialRepository.SaveNowAsync();
        }

        // Xử lý PurchaseProposalFormDetail - Cập nhật BiddingPackageDetailId
        if (details != null && details.Any())
        {
            foreach (var detail in details)
            {
                // Tìm các PurchaseProposalFormDetail có các trường giống với BiddingPackageDetail
                // và chưa có BiddingPackageDetailId
                var purchaseProposalFormDetails = await _purchaseProposalFormDetailRepository.Queryable()
                    .Where(ppfd =>
                        !ppfd.Delete &&
                        ppfd.BiddingPackageDetailId == null &&
                        ppfd.EquipmentGroupId == detail.EquipmentGroupId &&
                        ppfd.MaterialGroupId == detail.MaterialGroupId &&
                        ppfd.ConsumableMaterialGroupId == detail.ConsumableMaterialGroupId &&
                        ppfd.ExpenseGroupId == detail.ExpenseGroupId &&
                        ppfd.Quantity == detail.Quantity &&
                        (ppfd.Brand ?? string.Empty) == (detail.Brand ?? string.Empty) &&
                        (ppfd.Manufacturer ?? string.Empty) == (detail.Manufacturer ?? string.Empty) &&
                        (ppfd.Origin ?? string.Empty) == (detail.Origin ?? string.Empty) &&
                        (ppfd.TechnicalDescription ?? string.Empty) == (detail.TechnicalDescription ?? string.Empty))
                    .ToListAsync();

                // Cập nhật BiddingPackageDetailId cho các PurchaseProposalFormDetail tìm được
                foreach (var purchaseProposalFormDetail in purchaseProposalFormDetails)
                {
                    purchaseProposalFormDetail.BiddingPackageDetailId = detail.Id;
                    purchaseProposalFormDetail.UpdateDate = DateTime.Now;
                    purchaseProposalFormDetail.UpdatorId = _currentUserId;
                    await _purchaseProposalFormDetailRepository.UpdateAsync(purchaseProposalFormDetail);
                }
            }
            await _purchaseProposalFormDetailRepository.SaveNowAsync();
        }

        // Lấy lại dữ liệu đầy đủ với navigation properties
        var fullEntity = await _repository.QueryableAsNoTracking()
            .Include(x => x.Creator)
            .Include(x => x.Updator)
            .Include(x => x.Details)
                .ThenInclude(d => d.EquipmentGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.MaterialGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.ConsumableMaterialGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.ExpenseGroup)
            .FirstOrDefaultAsync(x => x.Id == newData.Id);

        var viewModel = _mapper.Map<BiddingPackageViewModel>(fullEntity);

        // Load PlanningMaterial cho Details
        if (viewModel?.Details != null && viewModel.Details.Any())
        {
            var detailIds = viewModel.Details.Select(d => d.Id).ToList();
            var planningMaterials = await _planningMaterialRepository.QueryableAsNoTracking()
                .Include(pm => pm.Material)
                .Where(pm => pm.BiddingPackageDetailId.HasValue && detailIds.Contains(pm.BiddingPackageDetailId.Value) && !pm.Delete)
                .ToListAsync();

            var planningMaterialDict = planningMaterials
                .GroupBy(pm => pm.BiddingPackageDetailId.Value)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var detail in viewModel.Details)
            {
                if (planningMaterialDict.TryGetValue(detail.Id, out var planningMaterial))
                {
                    detail.PlanningMaterialId = planningMaterial.Id;
                    detail.MaterialName = planningMaterial.Material != null ? planningMaterial.Material.Name : null;
                }
            }
        }

        return viewModel;
    }

    public async Task<BiddingPackageViewModel> Update(Guid id, PostBiddingPackageViewModel model)
    {
        var biddingPackage = await _repository.Queryable()
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (biddingPackage == null)
            throw new Exception($"Không tìm thấy BiddingPackage với Id {id} trong hệ thống!");
        
        _mapper.Map(model, biddingPackage);
        biddingPackage.UpdateDate = DateTime.Now;
        biddingPackage.UpdatorId = _currentUserId;

        if (model.Details != null)
        {
            var existingDetails = biddingPackage.Details.Where(d => !d.Delete).ToList();

            var incomingDetails = model.Details.Select(item => _mapper.Map<PostBiddingPackageDetailViewModel, BiddingPackageDetail>(item)).ToList();


            var detailsToKeep = new HashSet<Guid>();
            var detailsToCreate = new List<BiddingPackageDetail>();
            var matchedExistingDetails = new HashSet<Guid>(); 

            foreach (var incomingDetail in incomingDetails)
            {

                var existingDetail = existingDetails.FirstOrDefault(existing =>
                    !matchedExistingDetails.Contains(existing.Id) &&
                    existing.EquipmentGroupId == incomingDetail.EquipmentGroupId &&
                    existing.MaterialGroupId == incomingDetail.MaterialGroupId &&
                    existing.ConsumableMaterialGroupId == incomingDetail.ConsumableMaterialGroupId &&
                    existing.ExpenseGroupId == incomingDetail.ExpenseGroupId &&
                    existing.Quantity == incomingDetail.Quantity &&
                    (existing.Brand ?? string.Empty) == (incomingDetail.Brand ?? string.Empty) &&
                    (existing.Manufacturer ?? string.Empty) == (incomingDetail.Manufacturer ?? string.Empty) &&
                    (existing.Origin ?? string.Empty) == (incomingDetail.Origin ?? string.Empty) &&
                    (existing.TechnicalDescription ?? string.Empty) == (incomingDetail.TechnicalDescription ?? string.Empty));

                if (existingDetail != null)
                {

                    detailsToKeep.Add(existingDetail.Id);
                    matchedExistingDetails.Add(existingDetail.Id); 
                }
                else
                {
 
                    incomingDetail.Id = Guid.NewGuid();
                    incomingDetail.BiddingPackageId = biddingPackage.Id;
                    incomingDetail.CreatorId = _currentUserId;
                    incomingDetail.CreateDate = DateTime.Now;
                    detailsToCreate.Add(incomingDetail);
                }
            }
       
            var detailsToDelete = existingDetails.Where(existing =>
                !detailsToKeep.Contains(existing.Id)).ToList();

            if (detailsToDelete.Any())
            {
                var deletedDetailIds = detailsToDelete.Select(d => d.Id).ToList();

                foreach (var detailToDelete in detailsToDelete)
                {
                    detailToDelete.Delete = true;
                    detailToDelete.DeleteDate = DateTime.Now;
                    detailToDelete.DeletorId = _currentUserId;
                    await _detailRepository.UpdateAsync(detailToDelete);
                }
                await _detailRepository.SaveNowAsync();

                var planningMaterialsToUpdate = await _planningMaterialRepository.Queryable()
                    .Where(pm => pm.BiddingPackageDetailId.HasValue && deletedDetailIds.Contains(pm.BiddingPackageDetailId.Value) && !pm.Delete)
                    .ToListAsync();

                foreach (var planningMaterial in planningMaterialsToUpdate)
                {
                    planningMaterial.BiddingPackageDetailId = null;
                    planningMaterial.UpdateDate = DateTime.Now;
                    await _planningMaterialRepository.UpdateAsync(planningMaterial);
                }
                await _planningMaterialRepository.SaveNowAsync();
                var purchaseProposalFormDetailsToUpdate = await _purchaseProposalFormDetailRepository.Queryable()
                    .Where(ppfd => ppfd.BiddingPackageDetailId.HasValue && deletedDetailIds.Contains(ppfd.BiddingPackageDetailId.Value) && !ppfd.Delete)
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

            if (detailsToCreate.Any())
            {
                foreach (var detailToCreate in detailsToCreate)
                {
                    await _detailRepository.AddAsync(detailToCreate);
                }
                await _detailRepository.SaveNowAsync();
            }
        }
        else
        {
            var existingDetails = biddingPackage.Details.Where(d => !d.Delete).ToList();
            var deletedDetailIds = existingDetails.Select(d => d.Id).ToList();

            foreach (var oldDetail in existingDetails)
            {
                oldDetail.Delete = true;
                oldDetail.DeleteDate = DateTime.Now;
                oldDetail.DeletorId = _currentUserId;
                await _detailRepository.UpdateAsync(oldDetail);
            }
            await _detailRepository.SaveNowAsync();

            if (deletedDetailIds.Any())
            {
                var planningMaterialsToUpdate = await _planningMaterialRepository.Queryable()
                    .Where(pm => pm.BiddingPackageDetailId.HasValue && deletedDetailIds.Contains(pm.BiddingPackageDetailId.Value) && !pm.Delete)
                    .ToListAsync();

                foreach (var planningMaterial in planningMaterialsToUpdate)
                {
                    planningMaterial.BiddingPackageDetailId = null;
                    planningMaterial.UpdateDate = DateTime.Now;
                    await _planningMaterialRepository.UpdateAsync(planningMaterial);
                }
                await _planningMaterialRepository.SaveNowAsync();

                var purchaseProposalFormDetailsToUpdate = await _purchaseProposalFormDetailRepository.Queryable()
                    .Where(ppfd => ppfd.BiddingPackageDetailId.HasValue && deletedDetailIds.Contains(ppfd.BiddingPackageDetailId.Value) && !ppfd.Delete)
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

        await _repository.UpdateAsync(biddingPackage);
        await _repository.SaveNowAsync();

        if (model.Details != null && model.Details.Any())
        {
            var allDetails = await _detailRepository.Queryable()
                .Where(d => d.BiddingPackageId == id && !d.Delete)
                .ToListAsync();

            for (int i = 0; i < model.Details.Count; i++)
            {
                var detailItem = model.Details[i];
                var incomingDetail = _mapper.Map<PostBiddingPackageDetailViewModel, BiddingPackageDetail>(detailItem);

                var matchedDetail = allDetails.FirstOrDefault(d =>
                    d.EquipmentGroupId == incomingDetail.EquipmentGroupId &&
                    d.MaterialGroupId == incomingDetail.MaterialGroupId &&
                    d.ConsumableMaterialGroupId == incomingDetail.ConsumableMaterialGroupId &&
                    d.ExpenseGroupId == incomingDetail.ExpenseGroupId &&
                    d.Quantity == incomingDetail.Quantity &&
                    (d.Brand ?? string.Empty) == (incomingDetail.Brand ?? string.Empty) &&
                    (d.Manufacturer ?? string.Empty) == (incomingDetail.Manufacturer ?? string.Empty) &&
                    (d.Origin ?? string.Empty) == (incomingDetail.Origin ?? string.Empty) &&
                    (d.TechnicalDescription ?? string.Empty) == (incomingDetail.TechnicalDescription ?? string.Empty));

                if (matchedDetail != null && detailItem.PlanningMaterialId.HasValue && detailItem.PlanningMaterialId != Guid.Empty)
                {
                    var planningMaterial = await _planningMaterialRepository.FindAsync(detailItem.PlanningMaterialId.Value);
                    if (planningMaterial != null && !planningMaterial.Delete)
                    {
                        planningMaterial.BiddingPackageDetailId = matchedDetail.Id;
                        planningMaterial.UpdateDate = DateTime.Now;
                        await _planningMaterialRepository.UpdateAsync(planningMaterial);
                    }
                }
            }
            await _planningMaterialRepository.SaveNowAsync();
        }

        var fullEntity = await _repository.QueryableAsNoTracking()
            .Include(x => x.Creator)
            .Include(x => x.Updator)
            .Include(x => x.Details)
                .ThenInclude(d => d.EquipmentGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.MaterialGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.ConsumableMaterialGroup)
            .Include(x => x.Details)
                .ThenInclude(d => d.ExpenseGroup)
            .FirstOrDefaultAsync(x => x.Id == id);

        var viewModel = _mapper.Map<BiddingPackageViewModel>(fullEntity);

        if (viewModel?.Details != null && viewModel.Details.Any())
        {
            var detailIds = viewModel.Details.Select(d => d.Id).ToList();
            var planningMaterials = await _planningMaterialRepository.QueryableAsNoTracking()
                .Include(pm => pm.Material)
                .Where(pm => pm.BiddingPackageDetailId.HasValue && detailIds.Contains(pm.BiddingPackageDetailId.Value) && !pm.Delete)
                .ToListAsync();

            var planningMaterialDict = planningMaterials
                .GroupBy(pm => pm.BiddingPackageDetailId.Value)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var detail in viewModel.Details)
            {
                if (planningMaterialDict.TryGetValue(detail.Id, out var planningMaterial))
                {
                    detail.PlanningMaterialId = planningMaterial.Id;
                    detail.MaterialName = planningMaterial.Material != null ? planningMaterial.Material.Name : null;
                }
            }
        }

        return viewModel;
    }

    public async Task<bool> Delete(Guid id)
    {
        var biddingPackage = await _repository.FindAsync(id);
        if (biddingPackage == null || biddingPackage.Delete)
            return false;

        // Xóa mềm tất cả details
        var details = await _detailRepository.Queryable()
            .Where(d => d.BiddingPackageId == id && !d.Delete)
            .ToListAsync();

        // Lưu lại danh sách Id chi tiết để xử lý các bảng liên quan
        var deletedDetailIds = details.Select(d => d.Id).ToList();

        foreach (var detail in details)
        {
            detail.Delete = true;
            detail.DeleteDate = DateTime.Now;
            detail.DeletorId = _currentUserId;
        }

        // Set BiddingPackageDetailId về null cho PlanningMaterial liên quan
        if (deletedDetailIds.Any())
        {
            var planningMaterialsToUpdate = await _planningMaterialRepository.Queryable()
                .Where(pm => pm.BiddingPackageDetailId.HasValue &&
                             deletedDetailIds.Contains(pm.BiddingPackageDetailId.Value) &&
                             !pm.Delete)
                .ToListAsync();

            foreach (var planningMaterial in planningMaterialsToUpdate)
            {
                planningMaterial.BiddingPackageDetailId = null;
                planningMaterial.UpdateDate = DateTime.Now;
                await _planningMaterialRepository.UpdateAsync(planningMaterial);
            }
            await _planningMaterialRepository.SaveNowAsync();

            // Set BiddingPackageDetailId về null cho PurchaseProposalFormDetail liên quan
            var purchaseProposalFormDetailsToUpdate = await _purchaseProposalFormDetailRepository.Queryable()
                .Where(ppfd => ppfd.BiddingPackageDetailId.HasValue &&
                               deletedDetailIds.Contains(ppfd.BiddingPackageDetailId.Value) &&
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

        biddingPackage.Delete = true;
        biddingPackage.DeleteDate = DateTime.Now;
        biddingPackage.DeletorId = _currentUserId;

        await _repository.UpdateAsync(biddingPackage);
        await _repository.SaveNowAsync();

        return true;
    }
}
