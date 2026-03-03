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
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Payments;

public class PaymentRequestInvoiceService : MDMBaseService, IPaymentRequestInvoiceService
{
    private readonly IRepository<PaymentRequestInvoice> _repository;
    private readonly IRepository<Invoice> _invoiceRepository;
    private readonly IRepository<PaymentRequest> _paymentRequestRepository;

    private readonly Guid _currentUserId;

    public PaymentRequestInvoiceService(
        IRepository<PaymentRequestInvoice> repository,
        IRepository<Invoice> invoiceRepository,
        IRepository<PaymentRequest> paymentRequestRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _invoiceRepository = invoiceRepository;
        _paymentRequestRepository = paymentRequestRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<PaymentRequestInvoiceViewModel>> GetAll()
    {
        var paymentRequestInvoices = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.PaymentRequest)
            .Include(x => x.Invoice)
            .Where(x => !x.Delete));
            
        return paymentRequestInvoices.ProjectTo<PaymentRequestInvoiceViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<PaymentRequestInvoice> Add(PostPaymentRequestInvoiceViewModel model)
    {
        try
        {
            var paymentRequest = await _paymentRequestRepository.FindAsync(model.PaymentRequestId);
            if (paymentRequest == null)
                throw new Exception("Yêu cầu chi trả không tồn tại trong hệ thống.");

            var invoice = await _invoiceRepository.FindAsync(model.InvoiceId);
            if (invoice == null)
                throw new Exception("Hóa đơn không tồn tại trong hệ thống.");

            var data = _mapper.Map<PostPaymentRequestInvoiceViewModel, PaymentRequestInvoice>(model);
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
    public async Task<bool> Update(Guid id, PostPaymentRequestInvoiceViewModel model)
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
            var paymentRequestInvoice = await _repository.FindAsync(id);
            if (paymentRequestInvoice == null) return false;
            paymentRequestInvoice.Delete = true;
            paymentRequestInvoice.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}