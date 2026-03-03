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
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Suppliers;
using SkiaSharp;
using static System.Runtime.InteropServices.JavaScript.JSType;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Services.Contracts;

public class ContractService : MDMBaseService, IContractService
{
    private readonly IRepository<Contract> _repository;
    private readonly IRepository<ContractDetail> _contractDetailRepository;
    private readonly IRepository<PaymentMethod> _paymentMethodRepository;
    private readonly IRepository<ContractType> _contactTypeRepository;
    private readonly IRepository<PartnerType> _partnerTypeRepository;
    private readonly IRepository<FundingSource> _fundingSourceRepository;
    private readonly IRepository<ContractFunding> _contractFundingRepository;
    private readonly IRepository<ContractSupplier> _contractSupplierRepository;

    private readonly IRepository<LiquidationContract> _liquidationContractRepository;
    private readonly IRepository<Invoice> _invoicerRepository;
    private readonly IRepository<PaymentRequest> _paymentRequestRepository;
    private readonly IRepository<AdvancePaymentRequest> _advancePaymentRequestRepository;
    private readonly IRepository<Acceptance> _acceptanceRepository;

    private readonly Guid _currentUserId;

    public ContractService(
        IRepository<Contract> repository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IRepository<PaymentMethod> paymentMethodRepository,
        IRepository<ContractType> contactTypeRepository,
        IRepository<PartnerType> partnerTypeRepository,
        IRepository<ContractDetail> contractDetailRepository,
        IRepository<FundingSource> fundingSourceRepository,
    IRepository<ContractFunding> contractFundingRepository,
    IRepository<ContractSupplier> contractSupplierRepository,

    IRepository<LiquidationContract> liquidationContractRepository,
   IRepository<Invoice> invoicerRepository,
    IRepository<PaymentRequest> paymentRequestRepository,
    IRepository<AdvancePaymentRequest> advancePaymentRequestRepository,
    IRepository<Acceptance> acceptanceRepository,
    IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _currentUserId = GetCurrentUserId();
        _partnerTypeRepository = partnerTypeRepository;
        _contactTypeRepository = contactTypeRepository;
        _paymentMethodRepository = paymentMethodRepository;
        _contractDetailRepository = contractDetailRepository;
        _fundingSourceRepository = fundingSourceRepository;
        _contractFundingRepository = contractFundingRepository;
        _contractSupplierRepository = contractSupplierRepository;
        _liquidationContractRepository = liquidationContractRepository;
        _invoicerRepository = invoicerRepository;
        _paymentRequestRepository = paymentRequestRepository;
        _advancePaymentRequestRepository = advancePaymentRequestRepository;
        _acceptanceRepository = acceptanceRepository;
    }

    public async Task<IQueryable<ContractViewModel>> GetAll()
    {
        var contracts = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Type).Include(x => x.Status)
            .Include(x => x.PaymentMethod).Include(x => x.PartnerType)
            .Include(x => x.SupplierBankAccount).ThenInclude(x => x.Bank)
            .Where(x => !x.Delete));

        return contracts.ProjectTo<ContractViewModel>(_mapper.ConfigurationProvider);
    }
    public async Task<ContractbyIdViewModel?> GetById(Guid id)
    {
        var contract = await _repository.QueryableAsNoTracking()
            .Include(x => x.Type)
            .Include(x => x.Status)
            .Include(x => x.PaymentMethod)
            .Include(x => x.PartnerType)
            .Include(x => x.SupplierBankAccount)
                .ThenInclude(x => x.Bank)
            .Include(x => x.Fundings)
            .Include(x => x.Suppliers)
            .Include(x => x.Details)
            .Include(x => x.AdvancePaymentRequests)
            .Include(x => x.PaymentRequests)
            .Where(x => !x.Delete && x.Id == id)
            .ProjectTo<ContractbyIdViewModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        return contract;
    }

    public async Task<ContractViewModel> Add(PostContractViewModel model)
    {
        try
        {
            var paymentMethod = await _paymentMethodRepository.FindAsync(model.PaymentMethodId);
            if (paymentMethod == null || paymentMethod.Delete)
                throw new Exception("Phương thức thanh toán không tồn tại.");

            var contractType = await _contactTypeRepository.FindAsync(model.TypeId);
            if (contractType == null || contractType.Delete)
                throw new Exception("Loại hợp đồng không tồn tại.");

            if (model.Details == null || !model.Details.Any())
                throw new Exception("Hợp đồng phải có ít nhất 1 chi tiết.");

            if (model.Fundings == null || !model.Fundings.Any())
                throw new Exception("Hợp đồng phải có ít nhất 1 nguồn kinh phí.");

            //  Check tổng tiền nguồn kinh phí
            var totalFunding = model.Fundings.Sum(x => x.Amount);
            if (totalFunding != model.TotalAmount)
                throw new Exception("Tổng nguồn kinh phí phải bằng tổng giá trị hợp đồng.");

            var contract = _mapper.Map<Contract>(model);
            contract.CreateDate = DateTime.Now;

            //  Gán FK + CreateDate cho CHILDREN
            foreach (var d in contract.Details)
            {
                d.ContractId = contract.Id;
                d.CreateDate = DateTime.Now;
            }

            foreach (var f in contract.Fundings)
            {
                f.ContractId = contract.Id;
                f.CreateDate = DateTime.Now;
            }

            foreach (var s in contract.Suppliers)
            {
                s.ContractId = contract.Id;
                s.CreateDate = DateTime.Now;
            }

            // cascade insert
            await _repository.AddAsync(contract);
            await _repository.SaveNowAsync();

            var result = await _repository.QueryableAsNoTracking()
            .Include(x => x.Type).Include(x => x.Status)
            .Include(x => x.PaymentMethod).Include(x => x.PartnerType)
            .Include(x => x.SupplierBankAccount).ThenInclude(x => x.Bank)
            .Include(x => x.Fundings)
            .Include(x => x.Suppliers)
            .FirstOrDefaultAsync(x => x.Id == contract.Id);

            if (result == null)
                throw new Exception("Không tìm thấy hợp đồng vừa tạo.");

            return _mapper.Map<ContractViewModel>(result);
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi lưu hợp đồng: " + ex.Message);
        }
    }

    public async Task<ContractViewModel> Update(Guid id, PutContractViewModel model)
    {
        try
        {
            var isUsing =
           await _liquidationContractRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
            || await _invoicerRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
            || await _paymentRequestRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
            || await _advancePaymentRequestRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
            || await _acceptanceRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id);

            if (isUsing)
                throw new Exception("Hợp đồng đã phát sinh nghiệp vụ (nghiệm thu, thanh toán, hóa đơn...). Không thể sửa.");

            var paymentMethod = await _paymentMethodRepository.FindAsync(model.PaymentMethodId);
            if (paymentMethod == null || paymentMethod.Delete)
                throw new Exception("Phương thức thanh toán không tồn tại.");

            var contractType = await _contactTypeRepository.FindAsync(model.TypeId);
            if (contractType == null || contractType.Delete)
                throw new Exception("Loại hợp đồng không tồn tại.");

            if (model.Details == null || !model.Details.Any())
                throw new Exception("Hợp đồng phải có ít nhất 1 chi tiết.");

            if (model.Fundings == null || !model.Fundings.Any())
                throw new Exception("Hợp đồng phải có ít nhất 1 nguồn kinh phí.");

            if (model.Fundings.Sum(x => x.Amount) != model.TotalAmount)
                throw new Exception("Tổng nguồn kinh phí phải bằng tổng giá trị hợp đồng.");

            var contract = await _repository.FindAsync(id);
            if (contract is not { Delete: false }) throw new Exception($"Không tìm thấy hợp đồng Id {id}");

            contract = _mapper.Map(model, contract);
            contract.UpdateDate = DateTime.Now;

            await _contractFundingRepository.Queryable().Where(x => x.ContractId == id).ExecuteDeleteAsync();
            if (model.Fundings?.Any() == true)
            {
                var newFundings = model.Fundings.Select(vm =>
                {
                    var entity = _mapper.Map<ContractFunding>(vm);
                    entity.ContractId = contract.Id;
                    return entity;
                }).ToList();

                await _contractFundingRepository.AddRangeAsync(newFundings);
            }

            await _contractSupplierRepository.Queryable().Where(x => x.ContractId == id).ExecuteDeleteAsync();
            if (model.Suppliers?.Any() == true)
            {
                var newSuppliers = model.Suppliers.Select(vm =>
                {
                    var entity = _mapper.Map<ContractSupplier>(vm);
                    entity.ContractId = contract.Id;
                    return entity;
                }).ToList();

                await _contractSupplierRepository.AddRangeAsync(newSuppliers);
            }

            await _contractDetailRepository.Queryable().Where(x => x.ContractId == id).ExecuteDeleteAsync();
            if (model.Details?.Any() == true)
            {
                var newDetails = model.Details.Select(vm =>
                {
                    var entity = _mapper.Map<ContractDetail>(vm);
                    entity.ContractId = contract.Id;
                    return entity;
                }).ToList();

                await _contractDetailRepository.AddRangeAsync(newDetails);
            }

            await _repository.UpdateAsync(contract);
            await _repository.SaveNowAsync();
            await _contractFundingRepository.SaveNowAsync();
            await _contractSupplierRepository.SaveNowAsync();
            await _contractDetailRepository.SaveNowAsync();
            var result = await _repository.QueryableAsNoTracking()
                .Include(x => x.Type)
                .Include(x => x.Status)
                .Include(x => x.PaymentMethod)
                .Include(x => x.PartnerType)
                .Include(x => x.SupplierBankAccount).ThenInclude(x => x.Bank)
                .Include(x => x.Details.Where(d => !d.Delete))
                .Include(x => x.Fundings.Where(f => !f.Delete))
                .Include(x => x.Suppliers.Where(s => !s.Delete))
                .FirstOrDefaultAsync(x => x.Id == contract.Id);

            if (result == null)
                throw new Exception("Không tìm thấy hợp đồng vừa sửa.");

            return _mapper.Map<ContractViewModel>(result);
        }
        catch (DbUpdateException ex)
        {
            throw new Exception(ex.InnerException?.Message ?? ex.Message);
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
            //  Lấy contract + các bảng con
            var contract = await _repository.Queryable()
                .Include(x => x.Details)
                .Include(x => x.Fundings)
                .Include(x => x.Suppliers)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (contract == null || contract.Delete)
                throw new Exception($"Không tìm thấy Id {id} trong hệ thống");
            // Check đã được sử dụng ở bất kỳ bảng nào
            var isUsing =
            await _liquidationContractRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
             || await _invoicerRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
             || await _paymentRequestRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
             || await _advancePaymentRequestRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id)
             || await _acceptanceRepository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.ContractId == id);

            if (isUsing)
                throw new Exception("Hợp đồng đã phát sinh nghiệp vụ (nghiệm thu, thanh toán, hóa đơn...). Không được xóa.");

            if (contract.Details != null)
            {
                foreach (var d in contract.Details)
                {
                    d.Delete = true;
                    d.UpdateDate = DateTime.Now;
                }
            }
            if (contract.Fundings != null)
            {
                foreach (var f in contract.Fundings)
                {
                    f.Delete = true;
                    f.UpdateDate = DateTime.Now;
                }
            }
            if (contract.Suppliers != null)
            {
                foreach (var s in contract.Suppliers)
                {
                    s.Delete = true;
                    s.UpdateDate = DateTime.Now;
                }
            }

            contract.Delete = true;
            contract.UpdateDate = DateTime.Now;
            await _repository.UpdateAsync(contract);
            await _repository.SaveNowAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa hợp đồng: " + ex.Message);
        }
    }

}