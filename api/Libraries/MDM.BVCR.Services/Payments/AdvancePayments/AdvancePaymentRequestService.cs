using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Payments.AdvancePayments;
using MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments;
using MDM.BVCR.Services.Payments.AdvancePayments;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Payments.AdvancePayments;

public class AdvancePaymentRequestService : MDMBaseService, IAdvancePaymentRequestService
{
    private readonly IRepository<AdvancePaymentRequest> _repository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IRepository<SupplierBankAccount> _supplierBankAccountRepository;

    private readonly Guid _currentUserId;

    public AdvancePaymentRequestService(
        IRepository<AdvancePaymentRequest> repository,
        IRepository<Contract> contractRepository,
        IRepository<SupplierBankAccount> supplierBankAccountRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractRepository = contractRepository;
        _supplierBankAccountRepository = supplierBankAccountRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<AdvancePaymentRequestViewModel>> GetAll()
    {
        var advancePayments = await _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.SupplierBankAccount)
            .Include(x=>x.Requester)
            .Where(x => !x.Delete)
            .ToListAsync();
        
        var viewModels = advancePayments.Select(ap => _mapper.Map<AdvancePaymentRequestViewModel>(ap)).ToList();
        
        return viewModels.AsQueryable();
    }

    public async Task<AdvancePaymentRequestViewModel> Add(PostAdvancePaymentRequestViewModel model)
    {
        try
        {
            if (model.ContractId.HasValue)
            {
                var contract = await _contractRepository.FindAsync(model.ContractId.Value);
                if (contract == null)
                    throw new Exception("Hợp đồng không tồn tại trong hệ thống.");
            }

            if (model.SupplierBankAccountId.HasValue)
            {
                var supplierBankAccount = await _supplierBankAccountRepository.FindAsync(model.SupplierBankAccountId);
                if (supplierBankAccount == null)
                    throw new Exception("Tài khoản ngân hàng nhà cung cấp không tồn tại trong hệ thống.");
            }
               
            var newData = _mapper.Map<PostAdvancePaymentRequestViewModel, AdvancePaymentRequest>(model);
            newData.CreateDate = DateTime.Now;

            await _repository.AddAsync(newData);
            await _repository.SaveNowAsync();

            // Lấy lại dữ liệu đầy đủ với navigation properties
            var fullEntity = await _repository.QueryableAsNoTracking()
                .Include(x => x.Contract)
                .Include(x => x.SupplierBankAccount)
                .Include(x => x.Requester)
                .FirstOrDefaultAsync(x => x.Id == newData.Id);

            var viewModel = _mapper.Map<AdvancePaymentRequestViewModel>(fullEntity);
            return viewModel;
        }
        catch(Exception ex)
        {
            throw new Exception("Lỗi khi lưu: " + ex.Message);
        }    
    }

    public async Task<AdvancePaymentRequestViewModel> Update(Guid id, PostAdvancePaymentRequestViewModel model)
    {
        var advancePayment = await _repository.Queryable()
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (advancePayment == null)
            throw new Exception($"Không tìm thấy AdvancePaymentRequest với Id {id} trong hệ thống!");

        // Kiểm tra ContractId nếu có thay đổi
        if (model.ContractId.HasValue && model.ContractId.Value != advancePayment.ContractId)
        {
            var contract = await _contractRepository.FindAsync(model.ContractId.Value);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");
        }

        // Kiểm tra SupplierBankAccountId nếu có thay đổi
        if (model.SupplierBankAccountId != advancePayment.SupplierBankAccountId)
        {
            var supplierBankAccount = await _supplierBankAccountRepository.FindAsync(model.SupplierBankAccountId);
            if (supplierBankAccount == null)
                throw new Exception("Tài khoản ngân hàng nhà cung cấp không tồn tại trong hệ thống.");
        }

        // Cập nhật thông tin bằng AutoMapper
        _mapper.Map(model, advancePayment);
        advancePayment.UpdateDate = DateTime.Now;

        await _repository.UpdateAsync(advancePayment);
        await _repository.SaveNowAsync();

        // Lấy lại dữ liệu đầy đủ với navigation properties
        var fullEntity = await _repository.QueryableAsNoTracking()
            .Include(x => x.Contract)
            .Include(x => x.SupplierBankAccount)
            .Include(x => x.Requester)
            .FirstOrDefaultAsync(x => x.Id == id);

        var viewModel = _mapper.Map<AdvancePaymentRequestViewModel>(fullEntity);
        return viewModel;
    }

    public async Task<bool> Delete(Guid id)
    {
        var advancePayment = await _repository.FindAsync(id);
        if (advancePayment == null || advancePayment.Delete)
            return false;

        advancePayment.Delete = true;
        advancePayment.UpdateDate = DateTime.Now;

        await _repository.UpdateAsync(advancePayment);
        await _repository.SaveNowAsync();
        return true;
    }
}
