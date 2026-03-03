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
using MDM.BVCR.Services.Contracts.Acceptances;

namespace MDM.BVCR.Services.Contracts.Acceptances;

public class AcceptanceDetailService : MDMBaseService, IAcceptanceDetailService
{
    private readonly IRepository<AcceptanceDetail> _repository;
    private readonly IRepository<ContractDetail> _contractDetailRepository;
    private readonly IRepository<Acceptance> _acceptanceRepository;

    private readonly Guid _currentUserId;

    public AcceptanceDetailService(
        IRepository<AcceptanceDetail> repository,
        IRepository<ContractDetail> contractDetailRepository,
        IRepository<Acceptance> acceptanceRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractDetailRepository = contractDetailRepository;
        _acceptanceRepository = acceptanceRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<AcceptanceDetailViewModel>> GetAll()
    {
        var AcceptanceDetails = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.ContractDetail)
            .Include(x => x.Acceptance)
            .Where(x => !x.Delete));
            
        return AcceptanceDetails.ProjectTo<AcceptanceDetailViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<AcceptanceDetail> Add(PostAcceptanceDetailViewModel model)
    {
        try
        {
            var contractDetail = await _contractDetailRepository.FindAsync(model.ContractDetailId);
            if (contractDetail == null)
                throw new Exception("Loại hợp đồng không tồn tại trong hệ thống.");

            var acceptance = await _acceptanceRepository.FindAsync(model.AcceptanceId);
            if (acceptance == null)
                throw new Exception("Biên bản nghiệm thu không tồn tại trong hệ thống.");

            var data = _mapper.Map<AcceptanceDetail>(model);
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
    public async Task<bool> Update(Guid id, PostAcceptanceDetailViewModel model)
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
            var AcceptanceDetail = await _repository.FindAsync(id);
            if (AcceptanceDetail == null) return false;
            AcceptanceDetail.Delete = true;
            AcceptanceDetail.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}