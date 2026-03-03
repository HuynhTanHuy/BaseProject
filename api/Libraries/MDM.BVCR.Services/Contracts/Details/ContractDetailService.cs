using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Models.Storages;

namespace MDM.BVCR.Services.Contracts.Detail;

public class ContractDetailService : MDMBaseService, IContractDetailService
{
    private readonly IRepository<ContractDetail> _repository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IRepository<PurchaseProposalForm> _purchaseProposalFormRepository;

    private readonly Guid _currentUserId;

    public ContractDetailService(
        IRepository<ContractDetail> repository,
        IRepository<Contract> contractRepository,
        IRepository<PurchaseProposalForm> purchaseProposalFormRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractRepository = contractRepository;
        _purchaseProposalFormRepository = purchaseProposalFormRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<ContractDetailViewModel>> GetAll()
    {
        var contractDetails = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.BiddingPackageDetail)
            .Include(x => x.AcceptanceDetail)
            .Include(x => x.LiquidationContractDetail)
            .Where(x => !x.Delete));
            
        return contractDetails.ProjectTo<ContractDetailViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<ContractDetail> Add(PostContractDetailViewModel model)
    {
        try
        {
            var contract = await _contractRepository.FindAsync(model.ContractId);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

            //var purchaseProposalForm = await _purchaseProposalFormRepository.FindAsync(model.PurchaseProposalFormId);
            //if (purchaseProposalForm == null)
            //    throw new Exception("Mẫu đề xuất mua hàng không tồn tại trong hệ thống.");

            var data = _mapper.Map<ContractDetail>(model);
            data.CreateDate = DateTime.Now;

            await _repository.AddAsync(data);
            await _repository.SaveNowAsync();

            return data;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi lưu: " + ex.Message);
        }
    }
    public async Task<bool> Update(Guid id, PostContractDetailViewModel model)
    {
        try
        {
            var data = await _repository.Queryable().FirstOrDefaultAsync(x => !x.Delete && x.Id.Equals(id));
            if (data == null)
            {
                throw new Exception($"Không tìm thấy Id {id} trong hệ thống");
            }

            data = _mapper.Map(model, data);
            data.UpdateDate = DateTime.Now;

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
            var contractDetail = await _repository.FindAsync(id);
            if (contractDetail == null) return false;
            contractDetail.Delete = true;
            contractDetail.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}