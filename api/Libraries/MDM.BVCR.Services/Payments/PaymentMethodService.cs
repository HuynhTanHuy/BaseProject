using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Payments;

public class PaymentMethodService : MDMBaseService, IPaymentMethodService
{
    private readonly IRepository<PaymentMethod> _repository;

    private readonly Guid _currentUserId;

    public PaymentMethodService(
        IRepository<PaymentMethod> repository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<PaymentMethodViewModel>> GetAll()
    {
        var Payments = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Where(x => !x.Delete));
            
        return Payments.ProjectTo<PaymentMethodViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<PaymentMethod> Add(PostPaymentMethodViewModel model)
    {
        var vm = new PaymentMethodViewModel();
        try
        {
            var data = _mapper.Map<PostPaymentMethodViewModel, PaymentMethod>(model);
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
    public async Task<bool> Update(Guid id, PostPaymentMethodViewModel model)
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
            var Payment = await _repository.FindAsync(id);
            if (Payment == null) return false;
            Payment.Delete = true;
            Payment.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}