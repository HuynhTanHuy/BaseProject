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
using MDM.BVCR.Core.Models.Suppliers;

namespace MDM.BVCR.Services.Contracts.ContractSuppliers;

public class ContractSupplierService : MDMBaseService, IContractSupplierService
{
    private readonly IRepository<ContractSupplier> _repository;
    private readonly IRepository<Contract> _contractRepository;
    private readonly IRepository<Supplier> _supplierRepository;

    private readonly Guid _currentUserId;

    public ContractSupplierService(
        IRepository<ContractSupplier> repository,
        IRepository<Contract> contractRepository,
        IRepository<Supplier> supplierRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _contractRepository = contractRepository;
        _supplierRepository = supplierRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<ContractSupplierViewModel>> GetAll()
    {
        var ContractSuppliers = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Supplier)
            .Include(x => x.Contract)
            .Where(x => !x.Delete));
            
        return ContractSuppliers.ProjectTo<ContractSupplierViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<ContractSupplier> Add(PostContractSupplierViewModel model)
    {
        try
        {
            var contract = await _contractRepository.FindAsync(model.ContractId);
            if (contract == null)
                throw new Exception("Hợp đồng không tồn tại trong hệ thống.");

            var supplier = await _supplierRepository.FindAsync(model.SupplierId);
            if (supplier == null)
                throw new Exception("Nhà cung cấp không tồn tại trong hệ thống.");

            var data = _mapper.Map<ContractSupplier>(model);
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
    public async Task<bool> Update(Guid id, PostContractSupplierViewModel model)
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
            var contractSupplier = await _repository.FindAsync(id);
            if (contractSupplier == null) return false;
            contractSupplier.Delete = true;
            contractSupplier.UpdateDate = DateTime.Now;

            await _repository.SaveNowAsync();
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Lỗi khi xóa: " + ex.Message);
        }       
    }
}