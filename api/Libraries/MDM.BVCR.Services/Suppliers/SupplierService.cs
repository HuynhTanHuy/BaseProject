using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Suppliers;

public class SupplierService : MDMBaseService, ISupplierService
{
    private readonly IRepository<Supplier> _repository;
    private readonly IRepository<SupplierLegal> _supplierLegalRepository;
    private readonly IRepository<Staff> _staffRepository;
    private readonly IRepository<Place> _placeRepository;
    private readonly IRepository<SupplierBankAccount> _supplierBankAccountRepository;
    private readonly IRepository<Equipment> _equipmentRepository;

    private readonly Guid _currentUserId;

    public SupplierService(
        IRepository<Supplier> repository,
        IRepository<SupplierLegal> supplierLegalRepository,
        IRepository<Staff> staffRepository,
        IRepository<Place> placeRepository,
        IHttpContextAccessor httpContextAccessor, 
        IRepository<ApplicationUser> userRepository,
        IRepository<SupplierBankAccount> supplierBankAccountRepository,
        IRepository<Equipment> equipmentRepository,
        IMapper mapper)
        : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _supplierLegalRepository = supplierLegalRepository;
        _staffRepository = staffRepository;
        _placeRepository = placeRepository;
        _currentUserId = GetCurrentUserId();
        _placeRepository = placeRepository;
        _supplierBankAccountRepository = supplierBankAccountRepository;
        _equipmentRepository = equipmentRepository;
    }

    public async Task<IQueryable<SupplierViewModel>> GetAll()
    {
        var suppliers = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Place).Include(x => x.SupplierLegal)
            .Where(x => !x.Delete));
            
        return suppliers.ProjectTo<SupplierViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<Supplier> Add(PostSupplierViewModel model)
    {
        var staff = await _staffRepository.Queryable().FirstOrDefaultAsync(x => !x.Delete && x.UserId.Equals(_currentUserId));
        if (staff == null) throw new Exception("Nhân viên không tồn tại trong hệ thống.");

        if (model.SupplierLegalId == null)
            throw new Exception("SupplierLegalId không được để trống");

        // 1Lấy SupplierLegal
        var supplierLegal = await _supplierLegalRepository.FindAsync(model.SupplierLegalId);
        if (supplierLegal == null)
            throw new Exception("SupplierLegalId không tồn tại trong hệ thống");

        var legalCode = supplierLegal.Code.Trim().ToLower();

        // Lấy tất cả Supplier cùng SupplierLegalId
        var existedCodes = await _repository.QueryableAsNoTracking()
            .Where(x => !x.Delete && x.SupplierLegalId == model.SupplierLegalId)
            .Select(x => x.Code)
            .ToListAsync();

        // 3Tìm số thứ tự lớn nhất
        int nextIndex = 1;
        if (existedCodes.Any())
        {
            var maxIndex = existedCodes
                .Select(code =>
                {
                    if (string.IsNullOrWhiteSpace(code)) return 0;

                    var parts = code.Split('.');
                    if (parts.Length != 2) return 0;
                    if (parts[0].ToLower() != legalCode) return 0;

                    return int.TryParse(parts[1], out int number) ? number : 0;
                }).Max();
            nextIndex = maxIndex + 1;
        }

        // Sinh Code mới
        var newCode = $"{supplierLegal.Code}.{nextIndex}";

        // Kiểm tra Place nếu có
        if (model.PlaceId != null)
        {
            var place = await _placeRepository.FindAsync(model.PlaceId);
            if (place == null) throw new Exception("Địa điểm không tồn tại trong hệ thống");
        }

        var newData = _mapper.Map<Supplier>(model);
        newData.Code = newCode;
        newData.CreatorId = _currentUserId;
        newData.CreateDate = DateTime.Now;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();

        return newData;
    }


    public async Task<bool> Update(Guid id, PostSupplierViewModel model)
    {
        var staff = await _staffRepository.Queryable().FirstOrDefaultAsync(x => !x.Delete && x.UserId.Equals(_currentUserId));
        if (staff == null) throw new Exception("Nhân viên không tồn tại trong hệ thống.");

        if (model.PlaceId != null)
        {
            var place = await _placeRepository.FindAsync(model.PlaceId);
            if (place == null) throw new Exception("Địa điểm không tồn tại trong hệ thống");
        }

        var data = await _repository.Queryable().FirstOrDefaultAsync(x => !x.Delete && x.Id.Equals(id));
        if (data == null)
        {
            throw new Exception($"Không tìm thấy Id {id} trong hệ thống");
        }

        data = _mapper.Map(model, data);
        data.UpdateDate = DateTime.Now;
        data.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(data);
        await _repository.SaveNowAsync();
        return true;
    }
        
    public async Task<bool> Delete(Guid id)
    {
        var staff = await _staffRepository.Queryable().FirstOrDefaultAsync(x => !x.Delete && x.UserId.Equals(_currentUserId));
        if (staff == null) throw new Exception("Nhân viên không tồn tại trong hệ thống.");

        var supplier = await _repository.FindAsync(id);
        if (supplier == null || supplier.Delete)
            throw new Exception($"Không tìm thấy Id {id} trong hệ thống");

        var checkSupplier = await _repository.QueryableAsNoTracking().AnyAsync(x => !x.Delete && x.IsUsing && !x.Id.Equals(id) && x.SupplierLegalId.Equals(supplier.SupplierLegalId));
        if(!checkSupplier) throw new Exception($"Vui lòng thêm thông tin mới của đối tác trước khi xóa thông tin này!");

        // Check đã được sử dụng ở bất kỳ bảng nào
        var isUsing =
    await _supplierBankAccountRepository.QueryableAsNoTracking()
        .AnyAsync(x => !x.Delete && x.SupplierId == id)
    || await _equipmentRepository.QueryableAsNoTracking()
        .AnyAsync(x => !x.Delete && x.SupplierId == id);

        if (isUsing) throw new Exception("Đối tác đã được sử dụng. Không thể xóa.");

        supplier.Delete = true;
        supplier.DeleteDate = DateTime.Now;
        supplier.DeletorId = _currentUserId;

        await _repository.SaveNowAsync();
        return true;
    }
}