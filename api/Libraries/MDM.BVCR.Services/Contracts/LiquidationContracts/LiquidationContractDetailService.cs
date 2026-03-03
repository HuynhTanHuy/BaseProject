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

namespace MDM.BVCR.Services.Contracts.LiquidationContracts;

public class LiquidationContractDetailService : MDMBaseService, ILiquidationContractDetailService
{
    private readonly IRepository<LiquidationContractDetail> _repository;
    private readonly IRepository<ContractDetail> _contractDetailRepository;
    private readonly IRepository<LiquidationContract> _liquidationContractRepository;

    private readonly Guid _currentUserId;

    public LiquidationContractDetailService(
        IRepository<LiquidationContractDetail> repository,
        IRepository<ContractDetail> contractDetailRepository,
        IRepository<LiquidationContract> liquidationContractRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractDetailRepository = contractDetailRepository;
        _liquidationContractRepository = liquidationContractRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<LiquidationContractDetailViewModel>> GetAll()
    {
        var liquidationContracts = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.ContractDetail)
            .Include(x => x.LiquidationContract)
            .Where(x => !x.Delete));
            
        return liquidationContracts.ProjectTo<LiquidationContractDetailViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<LiquidationContractDetail> Add(PostLiquidationContractDetailViewModel model)
    {
        try
        {
            var contractDetail = await _contractDetailRepository.FindAsync(model.ContractDetailId);
            if (contractDetail == null)
                throw new Exception("Chi tiết hợp đồng không tồn tại trong hệ thống.");

            var liquidationContract = await _liquidationContractRepository.FindAsync(model.LiquidationContractId);
            if (liquidationContract == null)
                throw new Exception("Thanh lý hợp đồng không tồn tại trong hệ thống.");

            var data = _mapper.Map<PostLiquidationContractDetailViewModel, LiquidationContractDetail>(model);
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
    public async Task<bool> Update(Guid id, PostLiquidationContractDetailViewModel model)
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
            var liquidationContractDetail = await _repository.FindAsync(id);
            if (liquidationContractDetail == null) return false;
            liquidationContractDetail.Delete = true;
            liquidationContractDetail.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}