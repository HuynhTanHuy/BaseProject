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
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Suppliers;
using System.Linq;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNotes;

public class GoodsReceivedNoteService : MDMBaseService, IGoodsReceivedNoteService
{
    private readonly IRepository<GoodsReceivedNote> _goodsReceivedNoteRepository;
    private readonly IRepository<GoodsReceivedNoteEquipment> _goodsReceivedNoteEquipmentRepository;
    private readonly IRepository<GoodsReceivedNoteMaterial> _goodsReceivedNoteMaterialRepository;
    private readonly IRepository<GoodsReceivedNoteConsumableMaterial> _goodsReceivedNoteConsumableMaterialRepository;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IRepository<EquipmentManagement> _equipmentManagementRepository;
    private readonly IRepository<Material> _materialRepository;
    private readonly IRepository<ConsumableMaterial> _consumableMaterialRepository;
    private readonly IRepository<Staff> _staffRepository;
    private readonly IRepository<BiddingPackage> _biddingPackageRepository;
    private readonly IRepository<Supplier> _supplierRepository;
    private readonly IRepository<Storage> _storageRepository;

    private readonly Guid _currentUserId;

    public GoodsReceivedNoteService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<GoodsReceivedNote> goodsReceivedNoteRepository,
        IRepository<GoodsReceivedNoteEquipment> goodsReceivedNoteEquipmentRepository,
        IRepository<GoodsReceivedNoteMaterial> goodsReceivedNoteMaterialRepository,
        IRepository<GoodsReceivedNoteConsumableMaterial> goodsReceivedNoteConsumableMaterialRepository,
        IRepository<Equipment> equipmentRepository,
        IRepository<EquipmentManagement> equipmentManagementRepository,
        IRepository<Material> materialRepository,
        IRepository<ConsumableMaterial> consumableMaterialRepository,
        IRepository<Staff> staffRepository,
        IRepository<BiddingPackage> biddingPackageRepository,
        IRepository<Supplier> supplierRepository,
        IRepository<Storage> storageRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _storageRepository = storageRepository;
        _goodsReceivedNoteRepository = goodsReceivedNoteRepository;
        _goodsReceivedNoteEquipmentRepository = goodsReceivedNoteEquipmentRepository;
        _goodsReceivedNoteMaterialRepository = goodsReceivedNoteMaterialRepository;
        _goodsReceivedNoteConsumableMaterialRepository = goodsReceivedNoteConsumableMaterialRepository;
        _equipmentRepository = equipmentRepository;
        _equipmentManagementRepository = equipmentManagementRepository;
        _materialRepository = materialRepository;
        _consumableMaterialRepository = consumableMaterialRepository;
        _staffRepository = staffRepository;
        _biddingPackageRepository = biddingPackageRepository;
        _supplierRepository = supplierRepository;
        _currentUserId = GetCurrentUserId();
    }

    public async Task<IQueryable<GoodsReceivedNoteViewModel>> GetAll()
    {
        var notes = await Task.Run(() => _goodsReceivedNoteRepository.QueryableAsNoTracking()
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

        return notes.ProjectTo<GoodsReceivedNoteViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<(GoodsReceivedNote note, List<EquipmentViewModel> updatedEquipments)> Add(PostGoodsReceivedNoteViewModel model)
    {
        var storage = _storageRepository.QueryableAsNoTracking().FirstOrDefault(x => x.Id == model.StorageId);
        if (storage == null) throw new Exception("Không tìm thấy thông tin kho.");

        // Lấy tiền tố cho phiếu
        string prefix = storage.GoodsReceivedNotePrefix ?? "PNK"; // fallback nếu null

        if (storage == null)
            throw new Exception("Không tìm thấy thông tin kho.");

        string datePart = DateTime.Now.ToString("yyMM");
        var lastEntry = _goodsReceivedNoteRepository.QueryableAsNoTracking().Where(x => x.Code.StartsWith($"{prefix}.{datePart}")).OrderByDescending(x => x.Code).FirstOrDefault();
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

        //var existName = _goodsReceivedNoteRepository.QueryableAsNoTracking().Any(x =>!x.Delete && x.Name.ToLower() == model.Name.ToLower());
        //if (existName)
        //{
        //    throw new Exception($"Tên phiếu nhập kho {model.Name} đã tồn tại trong hệ thống!");
        //}

        //var existNumber = _goodsReceivedNoteRepository.QueryableAsNoTracking().Any(x => x.Number.ToLower() == model.Number.ToLower());
        //if (existNumber )
        //{
        //    throw new Exception($"Số hóa đơn phiếu nhập kho {model.Number} đã tồn tại trong hệ thống!");
        //}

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

        var newData = _mapper.Map<PostGoodsReceivedNoteViewModel, GoodsReceivedNote>(model);
        newData.Code = newCode;
        newData.Name = $"Phiếu nhập kho {newCode}";
        newData.Status = model.Status;
        newData.CreatorId = _currentUserId;

        if (newData.Equipments?.Any() == true)
        {
            bool isStoraged = model.Status == GoodsReceivedNoteStatus.Storaged;

            newData.Equipments = newData.Equipments.Select(x =>
            {
                x.GoodsReceivedNoteId = newData.Id;
                x.IsHandedOver = isStoraged;
                return x;
            }).ToList();

            var noteEquipmentIds = newData.Equipments.Select(x => x.EquipmentId).ToList();
            // Lấy tất cả thiết bị liên quan (kèm Managements)
            var equipments = await _equipmentRepository.Queryable().Include(x => x.Managements).Where(x => noteEquipmentIds.Contains(x.Id)).ToListAsync();
            // Nếu chưa nhập kho => chỉ update IsPending
            if (!isStoraged)
            {
                // Nếu chưa nhập kho → chỉ update IsPending
                equipments.ForEach(x => x.IsPending = true);
                await _equipmentRepository.UpdateRangeAsync(equipments);
            }
            else
            {
                // Nếu đã nhập kho => update trạng thái lưu kho/chờ thanh lý
                equipments.ForEach(x => x.Status = storage.Id.Equals(Guid.Parse("87AB24BD-BA2E-4E11-AD88-22CB9467344D")) ? EquipmentStatus.Status4 : EquipmentStatus.Status3);
                // Lấy nhân viên nhận bàn giao
                var assignee = await _staffRepository.Queryable()
                    .Include(x => x.Group)
                    .FirstOrDefaultAsync(x => x.Id == model.AssigneeId);

                if (assignee == null)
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
                        ManagementId = assignee.Id,
                        GroupId = assignee.GroupId,
                        StorageId = model.StorageId,
                        IsUsing = true,
                        CreateDate = DateTime.Now,
                        CreatorId = _currentUserId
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
                x.GoodsReceivedNoteId = newData.Id;
                x.IsHandedOver = (model.Status == GoodsReceivedNoteStatus.Storaged) ? true : false;
                return x;
            }).ToList();

            if (model.Status != GoodsReceivedNoteStatus.Storaged)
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
                x.GoodsReceivedNoteId = newData.Id;
                x.IsHandedOver = (model.Status == GoodsReceivedNoteStatus.Storaged) ? true : false;
                return x;
            }).ToList();

            if (model.Status != GoodsReceivedNoteStatus.Storaged)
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

        await _goodsReceivedNoteRepository.AddAsync(newData);
        await _goodsReceivedNoteRepository.SaveNowAsync();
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

    public async Task<(bool success, List<EquipmentViewModel> updatedEquipments)> Update(Guid id, PostGoodsReceivedNoteViewModel model)
    {
        var note = await _goodsReceivedNoteRepository.FindAsync(id);
        if (note is not { Delete: false }) throw new Exception($"Phiếu nhập kho có ID {id} không tồn tại trong hệ thống!");

        var oldNoteEquipments = await _goodsReceivedNoteEquipmentRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        var oldEquipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => oldNoteEquipments.Select(x => x.EquipmentId).Contains(x.Id)).ToListAsync();
        oldEquipments.ForEach(x =>
        {
            x.IsPending = false;
            x.Status = EquipmentStatus.Status1;
        });
        foreach (var oldNoteEquipment in oldNoteEquipments)
        {
            _goodsReceivedNoteEquipmentRepository.DeleteById(oldNoteEquipment.Id);
        }

        var oldNoteMaterials = await _goodsReceivedNoteMaterialRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        foreach (var oldNoteMaterial in oldNoteMaterials)
        {
            _goodsReceivedNoteMaterialRepository.Delete(oldNoteMaterial);
        }

        var oldNoteConsumableMaterials = await _goodsReceivedNoteConsumableMaterialRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        foreach (var oldNoteConsumableMaterial in oldNoteConsumableMaterials)
        {
            _goodsReceivedNoteConsumableMaterialRepository.Delete(oldNoteConsumableMaterial);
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
        List<Equipment> newEquipments = new();
        if (note.Equipments.Count > 0)
        {
            bool isStoraged = model.Status == GoodsReceivedNoteStatus.Storaged;
            note.Equipments = note.Equipments.Select(x =>
            {
                x.GoodsReceivedNoteId = note.Id;
                x.IsHandedOver = isStoraged;
                return x;
            }).ToList();

            var noteEquipmentIds = note.Equipments.Select(x => x.EquipmentId).ToList();
            newEquipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => noteEquipmentIds.Contains(x.Id)).ToListAsync();

            if (isStoraged) newEquipments.ForEach(x => x.IsPending = true);
            else newEquipments.ForEach(x => x.Status = EquipmentStatus.Status3);
        }

        if (note.Materials.Count > 0)
        {
            note.Materials = note.Materials.Select(x =>
            {
                x.GoodsReceivedNoteId = note.Id;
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
                x.GoodsReceivedNoteId = note.Id;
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
        await _goodsReceivedNoteRepository.UpdateAsync(note);
        await _goodsReceivedNoteEquipmentRepository.AddRangeAsync([.. note.Equipments]);
        await _goodsReceivedNoteMaterialRepository.AddRangeAsync([.. note.Materials]);
        await _goodsReceivedNoteConsumableMaterialRepository.AddRangeAsync([.. note.ConsumableMaterials]);

        await _goodsReceivedNoteRepository.SaveNowAsync();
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
        var note = await _goodsReceivedNoteRepository.FindAsync(id);
        if (note is not { Status: GoodsReceivedNoteStatus.Pending }) throw new Exception("Phiếu nhập kho: " + note.Status.GetDescription() + ". Không thể xóa!");
        note.Delete = true;
        note.DeleteDate = DateTime.Now;
        note.DeletorId = _currentUserId;
        await _goodsReceivedNoteRepository.UpdateAsync(note);

        var noteEquipments = await _goodsReceivedNoteEquipmentRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        foreach (var noteEquipment in noteEquipments)
        {
            var equipment = await _equipmentRepository.FindAsync(noteEquipment.EquipmentId);
            equipment.IsPending = false;
            await _equipmentRepository.UpdateAsync(equipment);
        }

        var noteMaterials = await _goodsReceivedNoteMaterialRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        foreach (var noteMaterial in noteMaterials)
        {
            var material = await _materialRepository.FindAsync(noteMaterial.MaterialId);
            material.PendingQuantity -= noteMaterial.Quantity;

            await _materialRepository.UpdateAsync(material);
        }

        var noteConsumableMaterials = await _goodsReceivedNoteConsumableMaterialRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        foreach (var noteConsumableMaterial in noteConsumableMaterials)
        {
            var consumableMaterial = await _consumableMaterialRepository.FindAsync(noteConsumableMaterial.ConsumableMaterialId);
            consumableMaterial.PendingQuantity -= noteConsumableMaterial.Quantity;

            await _consumableMaterialRepository.UpdateAsync(consumableMaterial);
        }

        await _goodsReceivedNoteRepository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Approve(Guid id, ApproveGoodsReceivedNoteViewModel model)
    {
        var note = await _goodsReceivedNoteRepository.FindAsync(id);
        if (note == null)
        {
            throw new Exception($"Phiếu xuất kho {id} không tồn tại trong hệ thống!");
        }
        else
        {
            if (note.Status != GoodsReceivedNoteStatus.Pending && note.Status != GoodsReceivedNoteStatus.NotApproved)
                throw new Exception($"Phiếu nhập kho không thể phê duyệt!");
        }

        note.Status = model.Status;
        note.NotApprovedReason = model.Reason;
        note.ApprovalStaffId = model.StaffId;
        note.ApprovalDate = model.Date;
        note.UpdateDate = DateTime.Now;
        note.UpdatorId = _currentUserId;
        await _goodsReceivedNoteRepository.UpdateAsync(note);
        await _goodsReceivedNoteRepository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Handover(Guid id, HandoverGoodsReceivedNoteViewModel model)
    {
        var note = await _goodsReceivedNoteRepository.Queryable().Include(x => x.Assignee).FirstOrDefaultAsync(x => x.Id == id);
        if (note == null) throw new Exception($"Phiếu nhập kho không tồn tại trong hệ thống!");

        Staff assignee = null;
        {
            assignee = await _staffRepository.Queryable().Include(x => x.Group).FirstOrDefaultAsync(x => x.Id == model.AssigneeId);
            if (assignee == null) throw new Exception($"Người nhận bàn giao không tồn tại trong hệ thống!");
        }

        note.Status = GoodsReceivedNoteStatus.Storaged;
        note.HandoverDate = model.Date;
        note.HandoverStaffId = model.HandoverStaffId;
        note.AssigneeId = model.AssigneeId;
        note.HandoverDepartmentId = model.HandoverDepartmentId;
        note.UpdateDate = DateTime.Now;
        note.UpdatorId = _currentUserId;
        await _goodsReceivedNoteRepository.UpdateAsync(note);

        var noteEquipments = await _goodsReceivedNoteEquipmentRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();

        //noteEquipments = _mapper.Map(model.Equipments, noteEquipments);
        foreach (var entity in noteEquipments)
        {
            var dto = model.Equipments.FirstOrDefault(e => e.EquipmentId == entity.EquipmentId);
            if (dto != null)
            {
                entity.Condition = dto.Condition;
                entity.IsHandedOver = dto.IsHandedOver;
                entity.GoodsReceivedNoteId = id;
            }
        }

        await _goodsReceivedNoteEquipmentRepository.UpdateRangeAsync(noteEquipments);

        foreach (var noteEquipment in noteEquipments.Where(noteEquipment => noteEquipment.IsHandedOver))
        {
            var equipment = await _equipmentRepository.Queryable().Include(x => x.Managements).FirstOrDefaultAsync(x => x.Id == noteEquipment.EquipmentId);
            equipment.Condition = noteEquipment.Condition;
            equipment.IsPending = false;
            equipment.Status = EquipmentStatus.Status3;

            foreach (var management in equipment.Managements.Where(x => x.IsUsing))
            {
                management.IsUsing = false;
            }

            await _equipmentRepository.UpdateAsync(equipment);

            // Thêm record vào EquipmentManagement
            var equipmentManagement = new EquipmentManagement
            {
                EquipmentId = equipment.Id,
                ManagementId = model.AssigneeId,
                GroupId = assignee?.GroupId,
                StorageId = note.StorageId,
                IsUsing = true,
                CreateDate = DateTime.Now,
                CreatorId = _currentUserId,
            };

            await _equipmentManagementRepository.AddAsync(equipmentManagement);
        }

        var noteMaterials = await _goodsReceivedNoteMaterialRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        //noteMaterials = _mapper.Map(model.Materials, noteMaterials);
        foreach (var entity in noteMaterials)
        {
            var dto = model.Materials.FirstOrDefault(m => m.MaterialId == entity.MaterialId);
            if (dto != null)
            {
                entity.Condition = dto.Condition;
                entity.IsHandedOver = dto.IsHandedOver;
                entity.Quantity = dto.Quantity;
                entity.GoodsReceivedNoteId = id;
            }
        }

        await _goodsReceivedNoteMaterialRepository.UpdateRangeAsync(noteMaterials);

        foreach (var noteMaterial in noteMaterials.Where(noteMaterial => noteMaterial.IsHandedOver))
        {
            var material = await _materialRepository.FindAsync(noteMaterial.MaterialId);
            material.Condition = noteMaterial.Condition;
            material.PendingQuantity -= noteMaterial.Quantity;
            material.Quantity += noteMaterial.Quantity;

            await _materialRepository.UpdateAsync(material);
        }

        var noteConsumableMaterials = await _goodsReceivedNoteConsumableMaterialRepository.GetAll().Where(x => x.GoodsReceivedNoteId == id).ToListAsync();
        //noteConsumableMaterials = _mapper.Map(model.ConsumableMaterials, noteConsumableMaterials);
        foreach (var entity in noteConsumableMaterials)
        {
            var dto = model.ConsumableMaterials.FirstOrDefault(c => c.ConsumableMaterialId == entity.ConsumableMaterialId);
            if (dto != null)
            {
                entity.IsHandedOver = dto.IsHandedOver;
                entity.Quantity = dto.Quantity;
                entity.GoodsReceivedNoteId = id;
            }
        }

        await _goodsReceivedNoteConsumableMaterialRepository.UpdateRangeAsync(noteConsumableMaterials);

        foreach (var noteConsumableMaterial in noteConsumableMaterials.Where(noteConsumableMaterial => noteConsumableMaterial.IsHandedOver))
        {
            var consumableMaterial = await _consumableMaterialRepository.FindAsync(noteConsumableMaterial.ConsumableMaterialId);
            consumableMaterial.PendingQuantity -= noteConsumableMaterial.Quantity;
            consumableMaterial.Quantity += noteConsumableMaterial.Quantity;

            await _consumableMaterialRepository.UpdateAsync(consumableMaterial);
        }

        await _goodsReceivedNoteRepository.SaveNowAsync();
        await _equipmentManagementRepository.SaveNowAsync();
        await _equipmentRepository.SaveNowAsync();
        return true;
    }
}