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

namespace MDM.BVCR.Services.Contracts.ContractTypes;

public class ContractTypeService : MDMBaseService, IContractTypeService
{
    private readonly IRepository<ContractType> _repository;

    private readonly Guid _currentUserId;

    public ContractTypeService(
        IRepository<ContractType> repository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<ContractTypeViewModel>> GetAll()
    {
        var contractTypes = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Where(x => !x.Delete));
        return contractTypes.ProjectTo<ContractTypeViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<ContractType> Add(PostContractTypeViewModel model)
    {
        try
        {
            var data = _mapper.Map<ContractType>(model);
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
    public async Task<bool> Update(Guid id, PostContractTypeViewModel model)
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
            var contractType = await _repository.FindAsync(id);
            if (contractType == null) return false;
            contractType.Delete = true;
            contractType.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}