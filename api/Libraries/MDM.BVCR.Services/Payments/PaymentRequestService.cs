using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Payments;
using MDM.BVCR.Domain.PostViewModels.Payments.AdvancePayments;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MDM.BVCR.Services.Payments;

public class PaymentRequestService : MDMBaseService, IPaymentRequestService
{
    private readonly IRepository<PaymentRequest> _repository;
    private readonly IRepository<PaymentMethod> _paymentMethodRepository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IRepository<Department> _departmentRepository;
    private readonly IRepository<PaymentRequestInvoice> _paymentRequestInvoiceRepository;
    private readonly IRepository<SupplierBankAccount> _supplierBankAccountRepository;
    private readonly IRepository<Staff> _staffRepository;

    private readonly Guid _currentUserId;

    public PaymentRequestService(
        IRepository<PaymentRequest> repository,

        IRepository<PaymentMethod> paymentMethodRepository,
        IRepository<Contract> contractRepository,
        IRepository<Department> departmentRepository,
        IRepository<PaymentRequestInvoice> paymentRequestInvoiceRepository,
        IRepository<SupplierBankAccount> supplierBankAccountRepository,
        IRepository<Staff> staffRepository, 
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _paymentMethodRepository = paymentMethodRepository;
        _contractRepository = contractRepository;
        _departmentRepository = departmentRepository;
        _paymentRequestInvoiceRepository = paymentRequestInvoiceRepository;
        _supplierBankAccountRepository = supplierBankAccountRepository; 
        _staffRepository = staffRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<PaymentRequestViewModel>> GetAll()
    {
        var Payments = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Requester)
            .Include(x => x.Contract)
            .Include(x => x.Department)
            .Include(x => x.PaymentMethod)
            .Include(x => x.SupplierBankAccount)
            .Include(x => x.PaymentRequestInvoices)
            .Where(x => !x.Delete));
            
        return Payments.ProjectTo<PaymentRequestViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<List<PaymentRequestViewModel>> Add(List<PostPaymentRequestViewModel> models)
    {
        var entities = new List<PaymentRequest>();

        if (models == null || models.Count == 0) return new List<PaymentRequestViewModel>();

        try
        {
            var contractIds = (await _contractRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();
            var supplierBankAccountIds = (await _supplierBankAccountRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();
            var paymentMethodIds = (await _paymentMethodRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();
            var departmentIds = (await _departmentRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();

            foreach (var model in models)
            {
                if (!contractIds.Contains(model.ContractId))
                    throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

                if (model.SupplierBankAccountId.HasValue)
                {
                    if(!supplierBankAccountIds.Contains(model.SupplierBankAccountId.Value))
                        throw new Exception("Tài khoản ngân hàng không tồn tại trong hệ thống.");
                }

                if (model.PaymentMethodId.HasValue)
                {
                    if (!paymentMethodIds.Contains(model.PaymentMethodId.Value))
                        throw new Exception("Phương thức thanh toán không tồn tại trong hệ thống.");
                }

                if (model.DepartmentId.HasValue)
                {
                    if (!departmentIds.Contains(model.DepartmentId.Value))
                        throw new Exception("Phòng không tồn tại trong hệ thống.");
                }

                var data = _mapper.Map<PostPaymentRequestViewModel, PaymentRequest>(model);
                data.CreateDate = DateTime.Now;

                entities.Add(data);
            }

            await _repository.AddRangeAsync(entities);
            await _repository.SaveNowAsync();

            var ids = entities.Select(x => x.Id).ToList();

            var result = await _repository
                .GetAll()
                .Where(x => ids.Contains(x.Id) && !x.Delete)
                .Include(x => x.Requester)
                .Include(x => x.Contract)
                .Include(x => x.Department)
                .Include(x => x.PaymentMethod)
                .Include(x => x.SupplierBankAccount)
                .Include(x => x.PaymentRequestInvoices)
                .ToListAsync();

            return _mapper.Map<List<PaymentRequestViewModel>>(result);
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi lưu: " + ex.Message);
        }
    }
    public async Task<List<PaymentRequestViewModel>> Update(List<PostPaymentRequestViewModel> models)
    {
        var validEntities = new List<PaymentRequest>();

        if (models == null || models.Count == 0) return new List<PaymentRequestViewModel>();

        try
        {
            var contractIds = (await _contractRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();
            var supplierBankAccountIds = (await _supplierBankAccountRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();
            var paymentMethodIds = (await _paymentMethodRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();
            var departmentIds = (await _departmentRepository.QueryableAsNoTracking().Select(x => x.Id).ToListAsync()).ToHashSet();

            var idsRequest = models.Select(x => x.Id).ToList();

            var entities = await _repository
                                .QueryableAsNoTracking()
                                .Where(x => idsRequest.Contains(x.Id) && !x.Delete)
                                .ToListAsync();

            foreach (var entity in entities) 
            {
                var model = models.First(x => x.Id == entity.Id);

                if (!contractIds.Contains(model.ContractId))
                    throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

                if (model.SupplierBankAccountId.HasValue && !supplierBankAccountIds.Contains(model.SupplierBankAccountId.Value))
                    throw new Exception("Tài khoản ngân hàng không tồn tại trong hệ thống.");

                if (model.PaymentMethodId.HasValue && !paymentMethodIds.Contains(model.PaymentMethodId.Value))
                    throw new Exception("Phương thức thanh toán không tồn tại trong hệ thống.");

                if (model.DepartmentId.HasValue && !departmentIds.Contains(model.DepartmentId.Value))
                    throw new Exception("Phòng không tồn tại trong hệ thống.");

                var data = _mapper.Map<PostPaymentRequestViewModel, PaymentRequest>(model);
                data.UpdateDate = DateTime.Now;

                validEntities.Add(data);
            }
            if (validEntities.Any())
            {
                await _repository.UpdateRangeAsync(validEntities);
                await _repository.SaveNowAsync();
            }

            var ids = validEntities.Select(x => x.Id).ToList();

            var result = await _repository
                .GetAll()
                .Where(x => ids.Contains(x.Id))
                .Include(x => x.Contract)
                .Include(x => x.SupplierBankAccount)
                .Include(x => x.Requester)
                .ToListAsync();

            return _mapper.Map<List<PaymentRequestViewModel>>(result);
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi cập nhật: " + ex.Message);
        }
    }

    public async Task<List<Guid>> Delete(List<Guid> idsRequest)
    {
        var entities = new List<PaymentRequest>();
        try
        {
            foreach (var id in idsRequest) 
            { 
                var Payment = await _repository.FindAsync(id);
                if (Payment == null) return new List<Guid>();
                Payment.Delete = true;
                Payment.UpdateDate = DateTime.Now;
                entities.Add(Payment);
            }

            if (entities.Any())
            {
                await _repository.UpdateRangeAsync(entities);
                await _repository.SaveNowAsync();
            }
            var ids = entities.Select(x => x.Id).ToList();

            return ids;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}