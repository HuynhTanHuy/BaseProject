using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Utility.Enums.Storages;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.ViewModels.Equipments;
using Microsoft.Identity.Client.Extensions.Msal;
using System.Diagnostics.Eventing.Reader;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNotes;

public class GoodsDeliveryNoteService : MDMBaseService, IGoodsDeliveryNoteService
{
    private readonly IRepository<GoodsDeliveryNote> _goodsDeliveryNoteRepository;
    private readonly IRepository<GoodsDeliveryNoteEquipment> _goodsDeliveryNoteEquipmentRepository;
    private readonly IRepository<GoodsDeliveryNoteMaterial> _goodsDeliveryNoteMaterialRepository;
    private readonly IRepository<GoodsDeliveryNoteConsumableMaterial> _goodsDeliveryNoteConsumableMaterialRepository;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IRepository<EquipmentManagement> _equipmentManagementRepository;
    private readonly IRepository<Material> _materialRepository;
    private readonly IRepository<ConsumableMaterial> _consumableMaterialRepository;
    private readonly IRepository<Staff> _staffRepository;
    private readonly IRepository<BiddingPackage> _biddingPackageRepository;
    private readonly IRepository<Supplier> _supplierRepository;
    private readonly IRepository<Core.Models.Storages.Storage> _storageRepository;
    private readonly IRepository<GoodsDeliveryNoteType> _goodsDeliveryNoteTypeRepository;

    private readonly Guid _currentUserId;

    public GoodsDeliveryNoteService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<GoodsDeliveryNote> goodsDeliveryNoteRepository,
        IRepository<GoodsDeliveryNoteEquipment> goodsDeliveryNoteEquipmentRepository,
        IRepository<GoodsDeliveryNoteMaterial> goodsDeliveryNoteMaterialRepository,
        IRepository<GoodsDeliveryNoteConsumableMaterial> goodsDeliveryNoteConsumableMaterialRepository,
        IRepository<Equipment> equipmentRepository,
        IRepository<EquipmentManagement> equipmentManagementRepository,
        IRepository<Material> materialRepository,
        IRepository<ConsumableMaterial> consumableMaterialRepository,
        IRepository<Staff> staffRepository,
        IRepository<BiddingPackage> biddingPackageRepository,
        IRepository<Supplier> supplierRepository,
        IRepository<Core.Models.Storages.Storage> storageRepository,
        IRepository<GoodsDeliveryNoteType> goodsDeliveryNoteTypeRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _storageRepository = storageRepository;
        _goodsDeliveryNoteRepository = goodsDeliveryNoteRepository;
        _goodsDeliveryNoteEquipmentRepository = goodsDeliveryNoteEquipmentRepository;
        _goodsDeliveryNoteMaterialRepository = goodsDeliveryNoteMaterialRepository;
        _goodsDeliveryNoteConsumableMaterialRepository = goodsDeliveryNoteConsumableMaterialRepository;
        _equipmentRepository = equipmentRepository;
        _equipmentManagementRepository = equipmentManagementRepository;
        _materialRepository = materialRepository;
        _consumableMaterialRepository = consumableMaterialRepository;
        _staffRepository = staffRepository;
        _biddingPackageRepository = biddingPackageRepository;
        _supplierRepository = supplierRepository;
        _goodsDeliveryNoteTypeRepository = goodsDeliveryNoteTypeRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<GoodsDeliveryNoteViewModel>> GetAll()
    {
        var notes = await Task.Run(() => _goodsDeliveryNoteRepository.Queryable()
        .Include(x => x.Type)
            .Include(x => x.BiddingPackage)
            .Include(x => x.RequestDepartment)
            .Include(x => x.ApprovalStaff)
            .Include(x => x.HandoverStaff)
            .Include(x => x.Assignee)
            .Include(x => x.HandoverDepartment)
            .Include(x => x.Supplier)
            .Include(x => x.Storage)
            .Include(x => x.Equipments)
            .Include(x => x.Materials)
            .Include(x => x.ConsumableMaterials)
            .Where(x => !x.Delete));

        return notes.ProjectTo<GoodsDeliveryNoteViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<(GoodsDeliveryNote note, List<EquipmentViewModel> updatedEquipments)> Add(PostGoodsDeliveryNoteViewModel model)
    {
        var storage = _storageRepository.QueryableAsNoTracking().FirstOrDefault(x => x.Id == model.StorageId);
        if (storage == null) throw new Exception("Không tìm thấy thông tin kho.");

        var goodsDeliveryNoteType = _goodsDeliveryNoteTypeRepository.QueryableAsNoTracking().FirstOrDefault(x => x.Id == model.TypeId);
        if (goodsDeliveryNoteType == null) throw new Exception("Không tìm thấy thông tin loại phiếu.");

        // Lấy tiền tố cho phiếu
        string prefix = storage.GoodsDeliveryNotePrefix ?? "PXK"; // fallback nếu null

        if (storage == null)
            throw new Exception("Không tìm thấy thông tin kho.");

        string datePart = DateTime.Now.ToString("yyMM");
        var lastEntry = _goodsDeliveryNoteRepository.QueryableAsNoTracking().Where(x => x.Code.StartsWith($"{prefix}.{datePart}")).OrderByDescending(x => x.Code).FirstOrDefault();
        int nextNumber = 1;
        if (lastEntry != null)
        {
            string lastCode = lastEntry.Code;
            string lastNumberPart = lastCode.Substring(lastCode.LastIndexOf('.') + 1);
            if (int.TryParse(lastNumberPart, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }
        string newCode = $"{prefix}.{datePart}.{nextNumber:D4}";


        if (model.BiddingPackageId != null)
        {
            var biddingPackage = await _biddingPackageRepository.FindAsync(model.BiddingPackageId);
            if (biddingPackage == null || biddingPackage.Delete)
                throw new Exception($"Không tìm thấy quyết định thầu có ID {model.BiddingPackageId} trong hệ thống!");
        }

        if (model.SupplierId != null)
        {
            var supplier = await _supplierRepository.FindAsync(model.SupplierId);
            if (supplier == null || supplier.Delete)
                throw new Exception($"Không tìm thấy đối tác có ID {model.SupplierId} trong hệ thống!");
        }

        var newData = _mapper.Map<PostGoodsDeliveryNoteViewModel, GoodsDeliveryNote>(model);
        newData.Code = newCode;
        newData.Name = $"Phiếu xuất kho {newCode}";
        newData.Status = model.Status;
        newData.CreatorId = _currentUserId;

        if (newData.Equipments?.Any() == true)
        {
            bool isReleased = model.Status == GoodsDeliveryNoteStatus.Released;

            newData.Equipments = newData.Equipments.Select(x =>
            {
                x.GoodsDeliveryNoteId = newData.Id;
                x.IsHandedOver = isReleased;
                return x;
            }).ToList();

            var noteEquipmentIds = newData.Equipments.Select(x => x.EquipmentId).ToList();
            var equipments = await _equipmentRepository.Queryable().Include(x => x.Managements).Where(x => noteEquipmentIds.Contains(x.Id)).ToListAsync();

            if (!isReleased)
            {
                // Nếu chưa xuất kho → chỉ update IsPending
                equipments.ForEach(x => { x.IsPending = true; x.Status = goodsDeliveryNoteType.IsWithSupplier ? EquipmentStatus.Status5 : x.Status; });
                await _equipmentRepository.UpdateRangeAsync(equipments);
            }
            else
            {
                // Nếu đã xuất kho => update trạng thái đang sử dụng/thanh lý
                equipments.ForEach(x => x.Status = goodsDeliveryNoteType.IsWithSupplier ? EquipmentStatus.Status6 : EquipmentStatus.Status1);
                // Lấy nhân viên nhận bàn giao
                var handoverStaff = await _staffRepository.Queryable()
                    .Include(x => x.Group)
                    .FirstOrDefaultAsync(x => x.Id == model.HandoverStaffId);

                if (handoverStaff == null)
                    throw new Exception($"Người nhận bàn giao không tồn tại trong hệ thống!");

                var newManagements = new List<EquipmentManagement>();

                foreach (var equipment in equipments)
                {
                    // Tắt tất cả bản ghi đang sử dụng
                    equipment.Managements
                        .Where(m => m.IsUsing)
                        .ToList()
                        .ForEach(m => m.IsUsing = false);

                    // Tạo Management mới
                    newManagements.Add(new EquipmentManagement
                    {
                        EquipmentId = equipment.Id,
                        DepartmentId = model.HandoverDepartmentId,
                        UsingStaffId = model.AssigneeId,
                        ManagementId = model.HandoverStaffId,
                        GroupId = handoverStaff?.GroupId,
                        StorageId = null,
                        IsUsing = true,
                        CreateDate = DateTime.Now,
                        CreatorId = _currentUserId,
                    });
                }
                await _equipmentRepository.UpdateRangeAsync(equipments);
                await _equipmentManagementRepository.AddRangeAsync(newManagements);
            }
        }

        if (newData.Materials != null && newData.Materials.Count > 0)
        {
            newData.Materials = newData.Materials.Select(x =>
            {
                x.GoodsDeliveryNoteId = newData.Id;
                x.IsHandedOver = (model.Status == GoodsDeliveryNoteStatus.Released) ? true : false;
                return x;
            }).ToList();

            if (model.Status != GoodsDeliveryNoteStatus.Released)
            {
                var tempMaterials = newData.Materials;
                var noteMaterialIds = newData.Materials.Select(x => x.Id).ToList();
                var materials = await _materialRepository.QueryableAsNoTracking().Where(x => noteMaterialIds.Contains(x.Id)).ToListAsync();

                materials = materials.Join(tempMaterials,
                    material => material.Id,
                    tempMaterial => tempMaterial.MaterialId,
                    (material, tempMaterial) =>
                    {
                        material.PendingQuantity += tempMaterial.Quantity;
                        return material;
                    }).ToList();
                await _materialRepository.UpdateRangeAsync(materials);
            }
        }

        if (newData.ConsumableMaterials != null && newData.ConsumableMaterials.Count > 0)
        {
            newData.ConsumableMaterials = newData.ConsumableMaterials.Select(x =>
            {
                x.GoodsDeliveryNoteId = newData.Id;
                x.IsHandedOver = (model.Status == GoodsDeliveryNoteStatus.Released) ? true : false;
                return x;
            }).ToList();

            if (model.Status != GoodsDeliveryNoteStatus.Released)
            {
                var tempConsumableMaterials = newData.ConsumableMaterials;
                var noteConsumableMaterialIds = newData.ConsumableMaterials.Select(x => x.Id).ToList();
                var consumableMaterials = await _consumableMaterialRepository.QueryableAsNoTracking().Where(x => noteConsumableMaterialIds.Contains(x.Id)).ToListAsync();

                consumableMaterials = consumableMaterials.Join(tempConsumableMaterials,
                    consumableMaterial => consumableMaterial.Id,
                    tempConsumableMaterial => tempConsumableMaterial.ConsumableMaterialId,
                    (consumableMaterial, tempConsumableMaterial) =>
                    {
                        consumableMaterial.PendingQuantity += tempConsumableMaterial.Quantity;
                        return consumableMaterial;
                    }).ToList();

                await _consumableMaterialRepository.UpdateRangeAsync(consumableMaterials);
            }
        }

        await _goodsDeliveryNoteRepository.AddAsync(newData);
        await _goodsDeliveryNoteRepository.SaveNowAsync();
        if (newData.Equipments.Count > 0)
        {
            await _equipmentRepository.SaveNowAsync();
            await _equipmentManagementRepository.SaveNowAsync();
        }
        if (newData.Materials.Count > 0)
        {
            await _materialRepository.SaveNowAsync();
        }
        if (newData.ConsumableMaterials.Count > 0)
        {
            await _consumableMaterialRepository.SaveNowAsync();
        }
        var updatedEquipments = await _equipmentRepository.QueryableAsNoTracking()
            //.Include(x => x.BiddingPackageItem).ThenInclude(x => x.BiddingPackage)
            .Include(x => x.EquipmentGroup)
            .Include(x => x.EquipmentType)
            .Include(x => x.FormingMethod)
            .Include(x => x.UsageLayout)
            .Include(x => x.FundingSource)
            .Include(x => x.Supplier)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Group)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Management)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Department)
            .Include(x => x.Managements)
            .ThenInclude(x => x.UsingStaff)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Storage).Include(x => x.Files)
            .ThenInclude(x => x.UploadFile)
    .Where(x => newData.Equipments.Select(e => e.EquipmentId).Contains(x.Id))
    .ToListAsync();

        var updatedEquipmentDatas = _mapper.Map<List<EquipmentViewModel>>(updatedEquipments);

        return (newData, updatedEquipmentDatas);
    }

    public async Task<(bool success, List<EquipmentViewModel> updatedEquipments)> Update(Guid id, PostGoodsDeliveryNoteViewModel model)
    {

        var note = await _goodsDeliveryNoteRepository.FindAsync(id);
        if (note is not { Delete: false }) throw new Exception($"Phiếu xuất kho có ID {id} không tồn tại trong hệ thống!");

        var oldNoteEquipments = await _goodsDeliveryNoteEquipmentRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();

        var oldEquipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => oldNoteEquipments.Select(x => x.EquipmentId).Contains(x.Id)).ToListAsync();
        oldEquipments.ForEach(x =>
        {
            x.IsPending = false;
            x.Status = EquipmentStatus.Status3;
        });
        foreach (var oldNoteEquipment in oldNoteEquipments)
        {
            _goodsDeliveryNoteEquipmentRepository.DeleteById(oldNoteEquipment.Id);
        }

        var oldNoteMaterials = await _goodsDeliveryNoteMaterialRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        foreach (var oldNoteMaterial in oldNoteMaterials)
        {
            _goodsDeliveryNoteMaterialRepository.Delete(oldNoteMaterial);
        }

        var oldNoteConsumableMaterials = await _goodsDeliveryNoteConsumableMaterialRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        foreach (var oldNoteConsumableMaterial in oldNoteConsumableMaterials)
        {
            _goodsDeliveryNoteConsumableMaterialRepository.Delete(oldNoteConsumableMaterial);
        }
        // Chưa kiểm tra vật tư, công cụ
        var oldNoteMaterialIds = oldNoteMaterials.Select(x => x.Id).ToList();
        var materials = await _materialRepository.QueryableAsNoTracking().Where(x => oldNoteMaterialIds.Contains(x.Id)).ToListAsync();
        materials = materials.Join(oldNoteMaterials,
            material => material.Id,
            oldMaterial => oldMaterial.MaterialId,
            (material, oldMaterial) =>
            {
                material.PendingQuantity -= oldMaterial.Quantity;
                return material;
            }).ToList();

        var oldNoteConsumableMaterialIds = oldNoteConsumableMaterials.Select(x => x.Id).ToList();
        var consumableMaterials = await _consumableMaterialRepository.QueryableAsNoTracking().Where(x => oldNoteConsumableMaterialIds.Contains(x.Id)).ToListAsync();
        consumableMaterials = consumableMaterials.Join(oldNoteConsumableMaterials,
            consumableMaterial => consumableMaterial.Id,
            oldConsumableMaterial => oldConsumableMaterial.ConsumableMaterialId,
            (consumableMaterial, oldConsumableMaterial) =>
            {
                consumableMaterial.PendingQuantity -= oldConsumableMaterial.Quantity;
                return consumableMaterial;
            }).ToList();

        note = _mapper.Map(model, note);
        note.UpdateDate = DateTime.Now;
        note.UpdatorId = _currentUserId;
        note.Status = model.Status;
        List<Equipment> newEquipments = new();
        if (note.Equipments is { Count: > 0 })
        {
            bool isReleased = model.Status == GoodsDeliveryNoteStatus.Released;
            note.Equipments = note.Equipments.Select(x =>
            {
                x.GoodsDeliveryNoteId = note.Id;
                x.IsHandedOver = isReleased;
                return x;
            }).ToList();

            var noteEquipmentIds = note.Equipments.Select(x => x.EquipmentId).ToList();
            newEquipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => noteEquipmentIds.Contains(x.Id)).ToListAsync();

            if (!isReleased) newEquipments.ForEach(x => x.IsPending = true);
            else newEquipments.ForEach(x => x.Status = EquipmentStatus.Status1);
        }

        if (note.Materials.Count > 0)
        {
            note.Materials = note.Materials.Select(x =>
            {
                x.GoodsDeliveryNoteId = note.Id;
                x.IsHandedOver = false;
                return x;
            }).ToList();

            var noteMaterialIds = note.Materials.Select(x => x.Id).ToList();
            var newMaterials = await _materialRepository.QueryableAsNoTracking().Where(x => noteMaterialIds.Contains(x.Id)).ToListAsync();

            var tempMaterials = note.Materials;
            newMaterials = newMaterials.Join(tempMaterials,
                material => material.Id,
                tempMaterial => tempMaterial.MaterialId,
                (material, tempMaterial) =>
                {
                    material.PendingQuantity += tempMaterial.Quantity;
                    return material;
                }).ToList();

            var mapMaterials = materials.ToDictionary(item => item.Id, item => item);
            foreach (var newMaterial in newMaterials)
            {
                if (mapMaterials.TryGetValue(newMaterial.Id, out var itemMaterial))
                {
                    itemMaterial.PendingQuantity = newMaterial.PendingQuantity;
                }
            }

            materials = [.. mapMaterials.Values, .. newMaterials.Where(x => !mapMaterials.ContainsKey(x.Id))];
        }

        if (note.ConsumableMaterials.Count > 0)
        {
            note.ConsumableMaterials = note.ConsumableMaterials.Select(x =>
            {
                x.GoodsDeliveryNoteId = note.Id;
                x.IsHandedOver = false;
                return x;
            }).ToList();

            var noteConsumableMaterialIds = note.ConsumableMaterials.Select(x => x.Id).ToList();
            var newConsumableMaterials = await _consumableMaterialRepository.QueryableAsNoTracking().Where(x => noteConsumableMaterialIds.Contains(x.Id)).ToListAsync();

            var tempConsumableMaterials = note.ConsumableMaterials;
            newConsumableMaterials = newConsumableMaterials.Join(tempConsumableMaterials,
                consumableMaterial => consumableMaterial.Id,
                tempConsumableMaterial => tempConsumableMaterial.ConsumableMaterialId,
                (consumableMaterial, tempConsumableMaterial) =>
                {
                    consumableMaterial.PendingQuantity += tempConsumableMaterial.Quantity;
                    return consumableMaterial;
                }).ToList();

            var mapConsumableMaterials = consumableMaterials.ToDictionary(item => item.Id, item => item);
            foreach (var newConsumableMaterial in newConsumableMaterials)
            {
                if (mapConsumableMaterials.TryGetValue(newConsumableMaterial.Id, out var itemConsumableMaterial))
                {
                    itemConsumableMaterial.PendingQuantity = newConsumableMaterial.PendingQuantity;
                }
            }

            consumableMaterials = [.. mapConsumableMaterials.Values, .. newConsumableMaterials.Where(x => !mapConsumableMaterials.ContainsKey(x.Id))];
        }

        var map = oldEquipments.ToDictionary(x => x.Id, x => x);
        foreach (var eq in newEquipments)
        {
            map[eq.Id] = eq; // nếu thiết bị có trong cả 2, thiết bị mới sẽ ghi đè thiết bị cũ
        }

        await _equipmentRepository.UpdateRangeAsync(map.Values.ToList());
        await _materialRepository.UpdateRangeAsync(materials);
        await _consumableMaterialRepository.UpdateRangeAsync(consumableMaterials);
        await _goodsDeliveryNoteRepository.UpdateAsync(note);
        await _goodsDeliveryNoteEquipmentRepository.AddRangeAsync([.. note.Equipments]);
        await _goodsDeliveryNoteMaterialRepository.AddRangeAsync([.. note.Materials]);
        await _goodsDeliveryNoteConsumableMaterialRepository.AddRangeAsync([.. note.ConsumableMaterials]);

        await _goodsDeliveryNoteRepository.SaveNowAsync();
        var updatedEquipments = await _equipmentRepository.QueryableAsNoTracking()
          //.Include(x => x.BiddingPackageItem).ThenInclude(x => x.BiddingPackage)
          .Include(x => x.EquipmentGroup)
          .Include(x => x.EquipmentType)
          .Include(x => x.FormingMethod)
          .Include(x => x.UsageLayout)
          .Include(x => x.FundingSource)
          .Include(x => x.Supplier)
          .Include(x => x.Managements)
          .ThenInclude(x => x.Group)
          .Include(x => x.Managements)
          .ThenInclude(x => x.Management)
          .Include(x => x.Managements)
          .ThenInclude(x => x.Department)
          .Include(x => x.Managements)
          .ThenInclude(x => x.UsingStaff)
          .Include(x => x.Managements)
          .ThenInclude(x => x.Storage).Include(x => x.Files)
          .ThenInclude(x => x.UploadFile)
  .Where(x => note.Equipments.Select(e => e.EquipmentId).Contains(x.Id))
  .ToListAsync();

        var updatedEquipmentDatas = _mapper.Map<List<EquipmentViewModel>>(updatedEquipments);

        return (true, updatedEquipmentDatas);
    }

    public async Task<bool> Delete(Guid id)
    {
        var note = await _goodsDeliveryNoteRepository.FindAsync(id);
        if (note is not { Status: GoodsDeliveryNoteStatus.Pending })
            throw new Exception("Phiếu xuất kho: " + note.Status.GetDescription() + ". Không thể xóa!");
        note.Delete = true;
        note.DeleteDate = DateTime.Now;
        note.DeletorId = _currentUserId;
        await _goodsDeliveryNoteRepository.UpdateAsync(note);

        var noteEquipments = await _goodsDeliveryNoteEquipmentRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        foreach (var noteEquipment in noteEquipments)
        {
            var equipment = await _equipmentRepository.FindAsync(noteEquipment.EquipmentId);
            equipment.IsPending = false;
            await _equipmentRepository.UpdateAsync(equipment);
        }

        var noteMaterials = await _goodsDeliveryNoteMaterialRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        foreach (var noteMaterial in noteMaterials)
        {
            var material = await _materialRepository.FindAsync(noteMaterial.MaterialId);
            material.PendingQuantity -= noteMaterial.Quantity;

            await _materialRepository.UpdateAsync(material);
        }

        var noteConsumableMaterials = await _goodsDeliveryNoteConsumableMaterialRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        foreach (var noteConsumableMaterial in noteConsumableMaterials)
        {
            var consumableMaterial = await _consumableMaterialRepository.FindAsync(noteConsumableMaterial.ConsumableMaterialId);
            consumableMaterial.PendingQuantity -= noteConsumableMaterial.Quantity;

            await _consumableMaterialRepository.UpdateAsync(consumableMaterial);
        }

        await _goodsDeliveryNoteRepository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Approve(Guid id, ApproveGoodsDeliveryNoteViewModel model)
    {
        var note = await _goodsDeliveryNoteRepository.FindAsync(id);
        if (note == null)
        {
            throw new Exception($"Phiếu xuất kho {id} không tồn tại trong hệ thống!");
        }
        else
        {
            if (note.Status != GoodsDeliveryNoteStatus.Pending && note.Status != GoodsDeliveryNoteStatus.NotApproved)
                throw new Exception($"Phiếu xuất kho không thể phê duyệt!");
        }
        note.Status = model.Status;
        note.NotApprovedReason = model.Reason;
        note.ApprovalStaffId = model.StaffId;
        note.ApprovalDate = model.Date;
        note.UpdateDate = DateTime.Now;
        note.UpdatorId = _currentUserId;

        await _goodsDeliveryNoteRepository.UpdateAsync(note);
        await _goodsDeliveryNoteRepository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Handover(Guid id, HandoverGoodsDeliveryNoteViewModel model)
    {
        var note = await _goodsDeliveryNoteRepository.Queryable().Include(x => x.HandoverStaff).FirstOrDefaultAsync(x => x.Id == id);
        if (note == null) throw new Exception($"Phiếu xuất kho không tồn tại trong hệ thống!");

        Staff handoverStaff = null;
        if (model.HandoverStaffId != null)
        {
            handoverStaff = await _staffRepository.Queryable().Include(x => x.Group).FirstOrDefaultAsync(x => x.Id == model.HandoverStaffId);
            if (handoverStaff == null) throw new Exception($"Người nhận bàn giao không tồn tại trong hệ thống!");
        }

        note.Status = GoodsDeliveryNoteStatus.Released;
        note.HandoverDate = model.Date;
        note.HandoverStaffId = model.HandoverStaffId;
        note.AssigneeId = model.AssigneeId;
        note.HandoverDepartmentId = model.HandoverDepartmentId;
        note.UpdateDate = DateTime.Now;
        note.UpdatorId = _currentUserId;

        await _goodsDeliveryNoteRepository.UpdateAsync(note);

        var noteEquipments = await _goodsDeliveryNoteEquipmentRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        //noteEquipments = _mapper.Map(note.Equipments, noteEquipments);
        foreach (var entity in noteEquipments)
        {
            var dto = model.Equipments.FirstOrDefault(e => e.EquipmentId == entity.EquipmentId);
            if (dto != null)
            {
                entity.Condition = dto.Condition;
                entity.IsHandedOver = dto.IsHandedOver;
                entity.GoodsDeliveryNoteId = id;
            }
        }


        await _goodsDeliveryNoteEquipmentRepository.UpdateRangeAsync(noteEquipments);

        foreach (var noteEquipment in noteEquipments.Where(noteEquipment => noteEquipment.IsHandedOver))
        {
            var equipment = await _equipmentRepository.Queryable().Include(x => x.Managements).FirstOrDefaultAsync(x => x.Id == noteEquipment.EquipmentId);
            equipment.Condition = noteEquipment.Condition;
            equipment.IsPending = false;
            equipment.Status = EquipmentStatus.Status1;

            foreach (var management in equipment.Managements.Where(x => x.IsUsing))
            {
                management.IsUsing = false;
            }

            await _equipmentRepository.UpdateAsync(equipment);

            // Thêm record vào EquipmentManagement
            var equipmentManagement = new EquipmentManagement
            {
                EquipmentId = equipment.Id,
                DepartmentId = note.HandoverDepartmentId,
                UsingStaffId = note.AssigneeId,
                ManagementId = note.HandoverStaffId,
                GroupId = handoverStaff?.GroupId,
                StorageId = null,
                IsUsing = true,
                CreateDate = DateTime.Now,
                CreatorId = _currentUserId,
            };

            await _equipmentManagementRepository.AddAsync(equipmentManagement);
        }

        var noteMaterials = await _goodsDeliveryNoteMaterialRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        noteMaterials = _mapper.Map(model.Materials, noteMaterials);

        await _goodsDeliveryNoteMaterialRepository.UpdateRangeAsync(noteMaterials);

        foreach (var noteMaterial in noteMaterials.Where(noteMaterial => noteMaterial.IsHandedOver))
        {
            var material = await _materialRepository.FindAsync(noteMaterial.MaterialId);
            material.PendingQuantity -= noteMaterial.Quantity;
            material.Quantity -= noteMaterial.Quantity;
            if (material.Quantity < 0)
            {
                throw new Exception($"Số lượng {material.Name} không đủ!");
            }
            material.Condition = noteMaterial.Condition;

            await _materialRepository.UpdateAsync(material);
        }

        var noteConsumableMaterials = await _goodsDeliveryNoteConsumableMaterialRepository.GetAll().Where(x => x.GoodsDeliveryNoteId == id).ToListAsync();
        noteConsumableMaterials = _mapper.Map(model.ConsumableMaterials, noteConsumableMaterials);

        await _goodsDeliveryNoteConsumableMaterialRepository.UpdateRangeAsync(noteConsumableMaterials);

        foreach (var noteConsumableMaterial in noteConsumableMaterials.Where(noteConsumableMaterial => noteConsumableMaterial.IsHandedOver))
        {
            var consumableMaterial = await _consumableMaterialRepository.FindAsync(noteConsumableMaterial.ConsumableMaterialId);
            consumableMaterial.PendingQuantity -= noteConsumableMaterial.Quantity;
            consumableMaterial.Quantity -= noteConsumableMaterial.Quantity;
            if (consumableMaterial.Quantity < 0)
            {
                throw new Exception($"Số lượng {consumableMaterial.Name} không đủ!");
            }

            await _consumableMaterialRepository.UpdateAsync(consumableMaterial);
        }

        await _goodsDeliveryNoteRepository.SaveNowAsync();
        await _equipmentManagementRepository.SaveNowAsync();
        await _equipmentRepository.SaveNowAsync();
        return true;
    }
}