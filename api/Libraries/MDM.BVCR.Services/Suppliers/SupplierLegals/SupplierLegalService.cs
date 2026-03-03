using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers.SupplierLegals;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers.SupplierLegals;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Suppliers.SupplierLegals;

public class SupplierLegalService : MDMBaseService, ISupplierLegalService
{
    private readonly IRepository<SupplierLegal> _repository;
    private readonly IRepository<Supplier> _supplierRepository;
    private readonly IRepository<SupplierBankAccount> _supplierBankAccountRepository;
    private readonly Guid _currentUserId;
    private readonly ISupplierService _supplierService;

    public SupplierLegalService(
          ISupplierService supplierService,
        IRepository<SupplierLegal> repository,
        IRepository<Supplier> supplierRepository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IRepository<SupplierBankAccount> supplierBankAccountRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _supplierRepository = supplierRepository;
        _currentUserId = GetCurrentUserId();
        _supplierService = supplierService;
        _supplierBankAccountRepository = supplierBankAccountRepository;
    }

   
    public async Task<IQueryable<SupplierLegalViewModel>> GetAll()
    {
        var supplierLegals = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Suppliers)
            .Where(x => !x.Delete));

        return supplierLegals.ProjectTo<SupplierLegalViewModel>(_mapper.ConfigurationProvider);
    }


    public async Task<SupplierLegalResultViewModel> Add(PostSupplierLegalViewModel model)
    {
        var existsCode = await _repository.QueryableAsNoTracking()
            .AnyAsync(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower().Trim());
        if (existsCode)  throw new Exception("Mã đối tác đã tồn tại.");

        if (!string.IsNullOrWhiteSpace(model.TaxCode))
        {
            var taxCode = model.TaxCode.Trim();
            var checkTaxCode = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => !x.Delete && x.TaxCode == taxCode);
            if (checkTaxCode != null)
                if (checkTaxCode != null) throw new Exception($"Mã số thuế đã tồn tại trong hệ thống.\n\nVui lòng kiểm tra lại!");
        }

        var legalCode = model.Code.Trim();


        var entity = _mapper.Map<PostSupplierLegalViewModel, SupplierLegal>(model);

        await _repository.AddAsync(entity);
        await _repository.SaveNowAsync();
        if (model.Suppliers != null && model.Suppliers.Any())
        {
            foreach (var supplierVm in model.Suppliers)
            {
                supplierVm.SupplierLegalId = entity.Id;

                await _supplierService.Add(supplierVm);
            }
        }
        var result = await _repository.QueryableAsNoTracking().Include(x => x.Suppliers).ThenInclude(x=>x.Place).FirstAsync(x => x.Id == entity.Id);
        return _mapper.Map<SupplierLegalResultViewModel>(result);
    }

    public async Task<SupplierLegalResultViewModel> Update(Guid id, PostSupplierLegalViewModel model)
    {
        var checkTaxCode = await _repository.QueryableAsNoTracking().FirstOrDefaultAsync(x => !x.Delete && !x.Id.Equals(id) && x.TaxCode.Equals(model.TaxCode.Trim()));
        if (checkTaxCode != null) throw new Exception($"Mã số thuế đã tồn tại trong hệ thống.\n\nVui lòng kiểm tra lại!");

        var data = await _repository.Queryable().FirstOrDefaultAsync(x => !x.Delete && x.Id == id);
        if (data == null) throw new Exception($"Không tìm thấy Id {id} trong hệ thống");

        var oldCode = data.Code?.Trim();
        var newCode = model.Code?.Trim();
        if (string.IsNullOrWhiteSpace(newCode)) throw new Exception("Mã đối tác không được để trống");

        // Check trùng Code
        var existsCode = await _repository.QueryableAsNoTracking()
            .AnyAsync(x => x.Id != id && !x.Delete && x.Code.ToLower() == newCode.ToLower());
        if (existsCode) throw new Exception("Mã đối tác đã tồn tại.");
        // Nếu Code thay đổi => update Supplier.Code
        if (!string.Equals(oldCode, newCode, StringComparison.OrdinalIgnoreCase))
        {
            var suppliers = await _supplierRepository.Queryable()
                .Where(x => !x.Delete && x.SupplierLegalId == id)
                .ToListAsync();

            foreach (var supplier in suppliers)
            {
                if (string.IsNullOrWhiteSpace(supplier.Code)) continue;

                var parts = supplier.Code.Split('.');
                if (parts.Length != 2) continue;

                if (!parts[0].Equals(oldCode, StringComparison.OrdinalIgnoreCase)) continue;

                if (!int.TryParse(parts[1], out var index)) continue;

                supplier.Code = $"{newCode}.{index}";
                supplier.UpdateDate = DateTime.Now;
            }
            await _supplierRepository.UpdateRangeAsync(suppliers);
        }

        data = _mapper.Map(model, data);
        data.UpdateDate = DateTime.Now;

        await _repository.UpdateAsync(data);
        await _repository.SaveNowAsync();

        var result = await _repository.QueryableAsNoTracking().Include(x => x.Suppliers).FirstAsync(x => x.Id == id);
        return _mapper.Map<SupplierLegalResultViewModel>(result);
    }

   
    public async Task<bool> Delete(Guid id)
    {
        var suppliers = await _supplierRepository.Queryable().Where(x => !x.Delete && x.SupplierLegalId == id).ToListAsync();

        // Check từng Supplier có đang được sử dụng không
        foreach (var supplier in suppliers)
        {
            var isUsing = await _supplierBankAccountRepository.QueryableAsNoTracking()
                .AnyAsync(x => !x.Delete && x.SupplierId == supplier.Id);

            if (isUsing)
                throw new Exception(
                    $"Đối tác {supplier.Name} đang được sử dụng. Không thể xóa."
                );
        }

        foreach (var supplier in suppliers)
        {
            await _supplierService.Delete(supplier.Id);
        }

        var data = await _repository.FindAsync(id);
        if (data == null || data.Delete)
            return false;

        data.Delete = true;
        //data.DeleteDate = DateTime.Now;
        //data.DeletorId = _currentUserId;
        await _repository.SaveNowAsync();
        return true;
    }
}