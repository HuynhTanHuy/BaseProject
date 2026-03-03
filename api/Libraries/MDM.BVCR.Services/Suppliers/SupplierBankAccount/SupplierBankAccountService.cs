using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using MDM.BVCR.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

public class SupplierBankAccountService
    : MDMBaseService, ISupplierBankAccountService
{
    private readonly IRepository<SupplierBankAccount> _repository;
    private readonly IRepository<Supplier> _supplierRepository;
    private readonly IRepository<Bank> _bankRepository;
    private readonly Guid _currentUserId;

    public SupplierBankAccountService(
        IRepository<SupplierBankAccount> repository,
        IRepository<Supplier> supplierRepository,
        IRepository<Bank> bankRepository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _supplierRepository = supplierRepository;
        _bankRepository = bankRepository;
        _currentUserId = GetCurrentUserId();
    }

 
    public IQueryable<SupplierBankAccountViewModel> GetAll()
    {
        return _repository.QueryableAsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Bank)
            .Where(x => !x.Delete)
            .ProjectTo<SupplierBankAccountViewModel>(_mapper.ConfigurationProvider);
    }


    public async Task<SupplierBankAccountViewModel> Add(PostSupplierBankAccountViewModel model)
    {
    
        var supplier = await _supplierRepository.FindAsync(model.SupplierId);
        if (supplier == null || supplier.Delete)
            throw new Exception("Đối tác không tồn tại trong hệ thống.");

        // check bank
        var bank = await _bankRepository.FindAsync(model.BankId);
        if (bank == null)
            throw new Exception("Ngân hàng không tồn tại trong hệ thống.");

     
        var exists = await _repository.QueryableAsNoTracking()
            .AnyAsync(x =>
                !x.Delete &&
                x.SupplierId == model.SupplierId &&
                x.AccountNumber == model.AccountNumber.Trim());

        if (exists)
            throw new Exception("Số tài khoản đã tồn tại cho đối tác này.");

        var entity = _mapper.Map<PostSupplierBankAccountViewModel, SupplierBankAccount>(model);
        entity.CreatorId = _currentUserId;

        await _repository.AddAsync(entity);
        await _repository.SaveNowAsync();

        var result = await _repository.QueryableAsNoTracking().Include(x => x.Bank).Include(x => x.Supplier).FirstAsync(x => x.Id == entity.Id);
        return _mapper.Map<SupplierBankAccountViewModel>(result);
    }


    public async Task<SupplierBankAccountViewModel> Update(Guid id, PostSupplierBankAccountViewModel model)
    {
        var data = await _repository.Queryable()
            .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);

        if (data == null)
            throw new Exception($"Id {id} không tại trong hệ thống.");

        // validate supplier
        var supplier = await _supplierRepository.FindAsync(model.SupplierId);
        if (supplier == null || supplier.Delete)
            throw new Exception("Đối tác không tồn tại trong hệ thống.");

        // validate bank
        var bank = await _bankRepository.FindAsync(model.BankId);
        if (bank == null)
            throw new Exception("Ngân hàng không tồn tại trong hệ thống.");

        // check duplicate account number
        var exists = await _repository.QueryableAsNoTracking()
            .AnyAsync(x =>
                !x.Delete &&
                x.Id != id &&
                x.SupplierId == model.SupplierId &&
                x.AccountNumber == model.AccountNumber.Trim());

        if (exists)
            throw new Exception("Số tài khoản đã tồn tại cho đối tác này.");

        _mapper.Map(model, data);
        data.UpdateDate = DateTime.Now;
        data.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(data);
        await _repository.SaveNowAsync();

        var result = await _repository.QueryableAsNoTracking().Include(x => x.Bank).Include(x => x.Supplier).FirstAsync(x => x.Id == id);
        return _mapper.Map<SupplierBankAccountViewModel>(result);
    }


    public async Task<bool> Delete(Guid id)
    {
        var data = await _repository.FindAsync(id);
        if (data == null || data.Delete)
            return false;

        data.Delete = true;
        data.DeleteDate = DateTime.Now;
        data.DeletorId = _currentUserId;

        await _repository.SaveNowAsync();
        return true;
    }
}
