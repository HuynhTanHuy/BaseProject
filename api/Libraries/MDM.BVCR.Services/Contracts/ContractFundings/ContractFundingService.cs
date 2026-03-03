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

namespace MDM.BVCR.Services.Contracts.ContractFundings;

public class ContractFundingService : MDMBaseService, IContractFundingService
{
    private readonly IRepository<ContractFunding> _repository;
    private readonly IRepository<Contract> _contractRepository;

    private readonly Guid _currentUserId;

    public ContractFundingService(
        IRepository<ContractFunding> repository,
        IRepository<Contract> contractRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractRepository = contractRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<ContractFundingViewModel>> GetAll()
    {
        var contractFundings = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.FundingSource)
            .Where(x => !x.Delete));
            
        return contractFundings.ProjectTo<ContractFundingViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<ContractFunding> Add(PostContractFundingViewModel model)
    {
        try
        {
            var contract = await _contractRepository.FindAsync(model.ContractId);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

            var data = _mapper.Map<ContractFunding>(model);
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
    public async Task<bool> Update(Guid id, PostContractFundingViewModel model)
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
            var contractFunding = await _repository.FindAsync(id);
            if (contractFunding == null) return false;
            contractFunding.Delete = true;
            contractFunding.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}