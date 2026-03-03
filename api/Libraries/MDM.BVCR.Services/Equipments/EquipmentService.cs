using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.CodeValidations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using QRCoder;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Services.Files;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Utility.Enums.Files;
using MDM.BVCR.Domain.ViewModels.Files;

namespace MDM.BVCR.Services.Equipments;

public class EquipmentService : MDMBaseService, IEquipmentService
{
    private readonly IRepository<Core.Models.Hospitals.Hospital> _hospitalRepository;
    private readonly IRepository<Equipment> _repository;
    private readonly IRepository<EquipmentFile> _equipmentFileRepository;
    private readonly IRepository<GoodsReceivedNote> _goodsReceivedNoteRepository;
    private readonly IRepository<GoodsDeliveryNote> _goodsDeliveryNoteRepository;
    private readonly IRepository<EquipmentManagement> _equipmentManagementRepository;
    private readonly IRepository<RepairHit> _repairHitRepository;
    private readonly IRepository<RepairRequest> _repairRequestRepository;
    private readonly Guid _currentUserId;
    private readonly IUploadFileService _uploadFileService;
    public EquipmentService(
        IUploadFileService uploadFileService,
        IRepository<Core.Models.Hospitals.Hospital> hospitalRepository,
        IRepository<Equipment> repository,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<RepairHit> repairHitRepository,
        IRepository<RepairRequest> repairRequestRepository,
        IRepository<EquipmentFile> equipmentFileRepository,
        IRepository<EquipmentManagement> equipmentManagementRepository,
        IRepository<GoodsReceivedNote> goodsReceivedNoteRepository,
        IRepository<GoodsDeliveryNote> goodsDeliveryNoteRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _uploadFileService = uploadFileService;
        _currentUserId = GetCurrentUserId();
        _repository = repository;
        _equipmentFileRepository = equipmentFileRepository;
        _hospitalRepository = hospitalRepository;
        _goodsReceivedNoteRepository = goodsReceivedNoteRepository;
        _goodsDeliveryNoteRepository = goodsDeliveryNoteRepository;
        _equipmentManagementRepository = equipmentManagementRepository;
        _repairHitRepository = repairHitRepository;
        _repairRequestRepository = repairRequestRepository;
    }

    public async Task<IQueryable<EquipmentViewModel>> GetAll()
    {
        var equipments = await Task.Run(() => _repository.QueryableAsNoTracking()
        //.Include(x => x.BiddingPackageItem).ThenInclude(x=>x.BiddingPackage)
            .Include(x => x.EquipmentGroup)
            .Include(x => x.EquipmentType)
            .Include(x => x.FormingMethod)
            .Include(x => x.UsageLayout)
            .Include(x => x.FundingSource)
            .Include(x => x.Supplier)
            .Include(x => x.EquipmentGMDN)
            .Include(x => x.Managements)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Group)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Management)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Department)
            .Include(x => x.Managements)
            .ThenInclude(x => x.UsingStaff)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Storage)
            .Include(x => x.Files)
            .ThenInclude(x => x.UploadFile)

            .Where(x => !x.Delete));

        return _mapper.Map<List<Equipment>, List<EquipmentViewModel>>([.. equipments]).AsQueryable();
    }
    // Lấy nhanh
    public IQueryable<EquipmentViewModel> GetSummary()
    {
        var query = _repository.QueryableAsNoTracking()
            .Where(x => !x.Delete)
            .Include(x => x.Managements)
            .Include(x => x.EquipmentGroup)
            .Include(x => x.EquipmentType)
            .Include(x => x.FormingMethod)
            .Include(x => x.UsageLayout)
            .Include(x => x.FundingSource)
            .Include(x => x.Supplier)
            //.Include(x => x.BiddingPackageItem)
            //    .ThenInclude(b => b.BiddingPackage)
            .Include(x => x.Files)
                .ThenInclude(f => f.UploadFile)
            .Include(x => x.EquipmentGMDN);
        return query.ProjectTo<EquipmentViewModel>(_mapper.ConfigurationProvider);
    }


    public async Task<EquipmentFilesViewModel> GetFiles(Guid id)
    {
        var equipmentFiles = await _equipmentFileRepository.QueryableAsNoTracking()
            .Where(x => x.EquipmentId == id)
            .Include(x => x.UploadFile)
            .Select(x => x.UploadFile)
            .ToListAsync();

        List<UploadFileInfoViewModel> MapFiles(UploadFileType type) =>
            equipmentFiles
                .Where(x => x.Type == type)
                .Select(x => new UploadFileInfoViewModel
                {
                    Id = x.Id,
                    Summary = x.Summary,
                    Uri = x.Path.Replace("\\", "/") +"/"+ x.Name
                }).ToList();

        var viewModel = new EquipmentFilesViewModel
        {
            LegalDocuments = MapFiles(UploadFileType.LegalDocument),
            TechnicalDocuments = MapFiles(UploadFileType.TechnicalDocument),
            Images = MapFiles(UploadFileType.EquipmentImage),
            LiquidationFiles = MapFiles(UploadFileType.Liquidation),
            ErrorExpressionImages = MapFiles(UploadFileType.ErrorExpression),
            OtherFiles = MapFiles(UploadFileType.Other)
        };

        return viewModel;
    }

    public async Task<AllInfoViewModel> GetAllInfo(Guid id)
    {

        var equipment = await _repository.QueryableAsNoTracking()
            .Include(x=>x.PurchaseProposalForm)
            .Include(x => x.WarrantyUnits).ThenInclude(x => x.CurrentUnit)
            .Include(x => x.MaintenanceUnits).ThenInclude(x => x.CurrentUnit)
            .Include(x => x.InspectionUnits).ThenInclude(x => x.CurrentUnit)
            .Include(x => x.RepairUnits).ThenInclude(x => x.CurrentUnit)
            .Include(x => x.LendingUnits).ThenInclude(x => x.Supplier)
            .Include(x => x.WarrantyHits).ThenInclude(x => x.WarrantyUnit)
            .Include(x => x.MaintenanceHits).ThenInclude(x => x.MaintenanceUnit)
            .Include(x => x.InspectionHits).ThenInclude(x => x.InspectionUnit)
            .Where(x => !x.Delete && x.Id == id)
            .ProjectTo<AllInfoViewModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        var repairHits = await _repairHitRepository.QueryableAsNoTracking()
           .Include(x => x.RepairUnit)
           .Where(x => !x.Delete && x.EquipmentId.Equals(id))
           .ProjectTo<RepairHitViewModel>(_mapper.ConfigurationProvider)
           .ToListAsync();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<RepairRequest, RepairRequestViewModel>()
               .ForMember(dest => dest.Files, opt => opt.Ignore()); 
        });

        // Tạo IMapper tạm thời
        var mapper = config.CreateMapper();
        var repairRequests = await _repairRequestRepository.QueryableAsNoTracking()
            .Where(x => !x.Delete && x.EquipmentId.Equals(id))
            .ProjectTo<RepairRequestViewModel>(config) // dùng config tạm thời
            .ToListAsync();

        var managements = await _equipmentManagementRepository.QueryableAsNoTracking()
            .Include(x => x.Group)
            .Include(x=>x.Management)
            .Include(x => x.Department)
            .Include(x => x.UsingStaff)
            .Include(x => x.Storage)
            .Where(x => !x.Delete && x.EquipmentId.Equals(id))
            .ProjectTo<EquipmentManagementViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
        var goodsDeliveryNotes = await _goodsDeliveryNoteRepository.QueryableAsNoTracking()
            .Include(x => x.RequestDepartment)
            .Include(x => x.ApprovalStaff)
            .Include(x => x.HandoverStaff)
            .Include(x => x.Assignee)
            .Include(x => x.HandoverDepartment)
            .Include(x => x.Supplier)
            .Include(x => x.Storage)
            .Where(x => !x.Delete && x.Equipments.Any(x=>x.EquipmentId.Equals(id)))
            .ProjectTo<GoodsDeliveryNoteViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
        var goodsReceivedNotes = await _goodsReceivedNoteRepository.QueryableAsNoTracking()
            .Include(x => x.RequestDepartment)
            .Include(x => x.ApprovalStaff)
            .Include(x => x.HandoverStaff)
            .Include(x => x.Assignee)
            .Include(x => x.HandoverDepartment)
            .Include(x => x.Supplier)
            .Include(x => x.Storage)
            .Where(x => !x.Delete && x.Equipments.Any(x => x.EquipmentId.Equals(id)))
            .ProjectTo<GoodsReceivedNoteViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
        if (equipment == null)
        {
            equipment = new AllInfoViewModel();
        }
        equipment.Managements = managements;
        equipment.RepairHits = repairHits;
        equipment.RepairRequests = repairRequests;
        equipment.GoodsDeliveryNotes = goodsDeliveryNotes;
        equipment.GoodsReceivedNotes = goodsReceivedNotes;

        return equipment;
    }
    public async Task<EquipmentQRViewModel> GetQR(Guid id)
    {
        var equipment = await _repository.QueryableAsNoTracking().Include(x => x.EquipmentGroup).Include(x => x.EquipmentType).FirstOrDefaultAsync(x => !x.Delete && x.Id.Equals(id));
        if (equipment == null)
        {
            throw new Exception("Thiết bị không tồn tại trong hệ thống!");
        }

        var hospital = await _hospitalRepository.QueryableAsNoTracking().FirstOrDefaultAsync();
        var qrGenerator = new QRCodeGenerator();

        var qrCodeText = $"{hospital.Name.ToUpper()}\r\n" +
            $"Mã thiết bị: {equipment.Code}\r\nTên: {equipment.Name}\r\n" +
            $"Loại: {equipment.EquipmentType.Name}\r\nNhóm: {equipment.EquipmentGroup.Name}\r\nTình trạng: {equipment.Condition.GetDescription()}\r\nTrạng thái: {equipment.Status.GetDescription()}\r\n" +
            $"Nhãn hiệu: {equipment.Brand}\r\nSố seri: {equipment.Serial}\r\nHãng sản xuất: {equipment.Manufacturer}\r\nXuất xứ: {equipment.Origin}\r\n" +
            $"Ngày sản xuất: {equipment.ManufacturingDate.Value.Date}\r\nNgày đưa vào sử dụng: {equipment.InServiceDate.Value.Date}";

        var qrCodeObject = new
        {
            Id = equipment.Id,
            Code = equipment.Code,
            qrCodeText = qrCodeText
        };

        var qrCodeJson = JsonConvert.SerializeObject(qrCodeObject);

        var qrCodeInfo = qrGenerator.CreateQrCode(qrCodeJson, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrCodeInfo);
        var qrBitmap = qrCode.GetGraphic(60);

        var result = new EquipmentQRViewModel
        {
            Code = equipment.Code,
            BitMap = qrBitmap
        };

        return result;
    }
    public async Task<bool> UpdateMainImage(Guid id, string image)
    {
        var equipmentFiles = await _equipmentFileRepository.Queryable().Include(x => x.UploadFile)
            .Where(x => x.EquipmentId == id).ToListAsync();

        if (equipmentFiles == null || equipmentFiles.Count == 0)
        {
            throw new Exception($"Thiết bị {id} chưa có ảnh trong hệ thống!");
        }

        var currentMain = equipmentFiles.FirstOrDefault(x => x.UploadFile.IsMain);
        if (currentMain != null)
        {
            currentMain.UploadFile.IsMain = false;
            await _equipmentFileRepository.UpdateAsync(currentMain);
        }
        string fileName = System.IO.Path.GetFileName(image);
        var newMain = equipmentFiles.FirstOrDefault(x => x.UploadFile.Name == fileName);
        if (newMain == null)
        {
            throw new Exception($"Không tìm thấy ảnh {image} thuộc thiết bị {id}!");
        }
        newMain.UploadFile.IsMain = true;
        await _equipmentFileRepository.UpdateAsync(newMain);
        await _equipmentFileRepository.SaveNowAsync();

        return true;
    }

    public async Task<List<UploadFile>> AddFile(Guid id, PostUploadFilesViewModel model)
    {
        var equipment = await _repository.FindAsync(id);
        if (equipment is not { Delete: false }) throw new Exception($"Thiết bị {id} không tồn tại trong hệ thống!");

        if (model.IsMain)
        {
            if (model.Files.Count > 1)
                throw new Exception("Chỉ sử dụng 1 ảnh làm ảnh chính!");

            var currentMainFile = equipment.Files.FirstOrDefault(x => x.UploadFile.IsMain);
            if (currentMainFile != null)
            {
                currentMainFile.UploadFile.IsMain = false;
            }
        }
        var uploadedFiles = await _uploadFileService.AddMultiple(model, equipment.Id);

        if (uploadedFiles?.Any() == true)
        {
            var equipmentFiles = uploadedFiles.Select(x => new EquipmentFile
            {
                EquipmentId = equipment.Id,
                UploadFileId = x.Id,
            }).ToList();

            await _equipmentFileRepository.AddRangeAsync(equipmentFiles);
        }
        await _equipmentFileRepository.SaveNowAsync();
        return uploadedFiles;
    }

    public async Task<bool> DeleteFiles(Guid equipmentId, List<Guid> fileIds)
    {
        var equipment = await _repository.Queryable().Include(x=>x.Files).FirstOrDefaultAsync(x=>!x.Delete && x.Id.Equals(equipmentId));
        if (equipment ==null)
            throw new Exception($"Thiết bị {equipmentId} không tồn tại trong hệ thống!");

        if (fileIds == null || fileIds.Count == 0)
            throw new Exception("Danh sách file cần xóa đang trống!");

        var equipmentFiles = equipment.Files.Where(x => fileIds.Contains(x.UploadFileId)).ToList();

        if (!equipmentFiles.Any())
            throw new Exception("Không tìm thấy file nào khớp với thiết bị này!");

        // Xóa liên kết trong bảng EquipmentFile
        _equipmentFileRepository.RemoveRange(equipmentFiles);
        await _equipmentFileRepository.SaveNowAsync();

        // Xóa file vật lý
        await _uploadFileService.DeleteMultiple(fileIds);
        return true;
    }

    public async Task<EquipmentViewModel> Add(PostEquipmentViewModel model)
    {
        string errorMessage;
        string defaultCode = "GGG.yymm.T.xxxxxx";

        if (!EquipmentCode.IsValidFormat(model.Code, out errorMessage))
        {
            throw new Exception(errorMessage);
        }

        if (EquipmentCode.IsDifferentFromDefault(model.Code, defaultCode))
        {
            var existCode = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã thiết bị {model.Code} đã tồn tại trong hệ thống!");
            }
        }

        //var existName = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Name.ToLower() == model.Name.ToLower());
        //if (existName)
        //{
        //    throw new Exception($"Tên thiết bị {model.Name} đã tồn tại trong hệ thống!");
        //}

        var newData = _mapper.Map<PostEquipmentViewModel, Equipment>(model);
        newData.CreatorId = _currentUserId;
        
        if (model.Management != null)
        {
            var management = _mapper.Map<EquipmentManagement>(model.Management);
            management.IsUsing = true;
            management.CreatorId = _currentUserId;
            newData.Managements = new List<EquipmentManagement> { management };
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();

        var fullEntity = await _repository.QueryableAsNoTracking()
        //.Include(x => x.BiddingPackageItem).ThenInclude(x => x.BiddingPackage)
            .Include(x => x.EquipmentGroup)
            .Include(x => x.EquipmentType)
            .Include(x => x.FormingMethod)
            .Include(x => x.UsageLayout)
            .Include(x => x.FundingSource)
            .Include(x => x.Supplier)
             .Include(x => x.EquipmentGMDN)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Group)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Management)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Department)
            .Include(x => x.Managements)
            .ThenInclude(x => x.UsingStaff)
            .Include(x => x.Managements)
            .ThenInclude(x => x.Storage)
                                  .FirstOrDefaultAsync(x => x.Id == newData.Id);

        return _mapper.Map<EquipmentViewModel>(fullEntity);

    }

    public async Task<EquipmentViewModel> Update(Guid id, PostEquipmentViewModel model)
    {
        string errorMessage;
        string defaultCode = "GGG.yymm.T.xxxxxx";

        if (!EquipmentCode.IsValidFormat(model.Code, out errorMessage))
        {
            throw new Exception(errorMessage);
        }

        if (EquipmentCode.IsDifferentFromDefault(model.Code, defaultCode))
        {
            var existCode = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Code.ToLower() == model.Code.ToLower());
            if (existCode)
            {
                throw new Exception($"Mã thiết bị {model.Code} đã tồn tại trong hệ thống!");
            }
        }

        //var existName = _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Id != id && x.Name.ToLower() == model.Name.ToLower());
        //if (existName)
        //{
        //    throw new Exception($"Tên thiết bị {model.Name} đã tồn tại trong hệ thống!");
        //}

        var equipment = await _repository.FindAsync(id);
        if (equipment is not { Delete: false }) throw new Exception($"Thiết bị không tồn tại trong hệ thống!");

        //var oldFiles = await _equipmentFileRepository.QueryableAsNoTracking().Where(x => x.EquipmentId == id).ToListAsync();
        //if (oldFiles.Count > 0)
        //{
        //    oldFiles.ForEach(x => _equipmentFileRepository.Delete(x));
        //}

        equipment = _mapper.Map(model, equipment);

        //if (model.FileIds is { Count: > 0 })
        //{
        //    var equipmentFiles = model.FileIds.Select(x => new EquipmentFile
        //    {
        //        EquipmentId = equipment.Id,
        //        UploadFileId = x
        //    }).ToList();

        //    await _equipmentFileRepository.AddRangeAsync(equipmentFiles);
        //}

        equipment.UpdateDate = DateTime.Now;
        equipment.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(equipment);
        await _repository.SaveNowAsync();

        
        var fullEntity = await _repository.QueryableAsNoTracking()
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
                                  .FirstOrDefaultAsync(x => x.Id == equipment.Id);

        return _mapper.Map<EquipmentViewModel>(fullEntity);
    }

    public async Task<bool> Delete(Guid id)
    {
        var equipment = await _repository.FindAsync(id);
        if (equipment == null || equipment.Delete) return false;
        equipment.Delete = true;
        equipment.DeleteDate = DateTime.Now;
        equipment.DeletorId = _currentUserId;

        await _repository.UpdateAsync(equipment);
        await _repository.SaveNowAsync();
        return true;
    }
    public async Task<List<EquipmentViewModel>> AddMultiple(List<PostEquipmentViewModel> models)
    {
        if (models == null || !models.Any())
            throw new Exception("Danh sách thiết bị đang trống!");

        string defaultCode = "GGG.yymm.T.xxxxxx";

       //Check serial trùng
        var duplicatedInModels = models
            .GroupBy(m => m.Serial.ToLower().Trim())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicatedInModels.Any())
        {
            throw new Exception($"Danh sách nhập vào có mã bị trùng: {string.Join(", ", duplicatedInModels)}");
        }


        var newEntities = new List<Equipment>();

        foreach (var model in models)
        {
            // Validate format code
            if (!EquipmentCode.IsValidFormat(model.Code, out var errorMessage))
                throw new Exception(errorMessage);

            // Check duplicate code
            if (EquipmentCode.IsDifferentFromDefault(model.Code, defaultCode) &&
                _repository.QueryableAsNoTracking().Any(x => !x.Delete && x.Code.ToLower() == model.Code.ToLower()))
            {
                throw new Exception($"Mã thiết bị {model.Code} đã tồn tại trong hệ thống!");
            }

            // Mapping
            var newData = _mapper.Map<Equipment>(model);
            newData.CreatorId = _currentUserId;

            // Tạo Management nếu có
            if (model.Management != null)
            {
                var management = _mapper.Map<EquipmentManagement>(model.Management);
                management.IsUsing = true;
                management.CreatorId = _currentUserId;
                newData.Managements = new List<EquipmentManagement> { management };
            }

            newEntities.Add(newData);
        }
        await _repository.AddRangeAsync(newEntities);
        await _repository.SaveNowAsync();

        var newIds = newEntities.Select(e => e.Id).ToList();

        // Lấy dữ liệu vừa thêm từ DB
        // Có thể tối ưu bằng AutoMapper ProjectTo nhưng phải chắc chắn AutoMapper mapping đủ tất cả file / management / image....
    //    var results = await _repository.QueryableAsNoTracking()
    //.Where(x => newIds.Contains(x.Id))
    //.ProjectTo<EquipmentViewModel>(_mapper.ConfigurationProvider)
    //.ToListAsync();

        var results = await _repository.QueryableAsNoTracking()
     .Where(x => newIds.Contains(x.Id))
     //.Include(x => x.BiddingPackageItem).ThenInclude(x => x.BiddingPackage)
     .Include(x => x.EquipmentGroup)
     .Include(x => x.EquipmentType)
     .Include(x => x.FormingMethod)
     .Include(x => x.UsageLayout)
     .Include(x => x.FundingSource)
     .Include(x => x.Supplier)
     .Include(x => x.Managements)
         .ThenInclude(m => m.Group)
     .Include(x => x.Managements)
         .ThenInclude(m => m.Management)
     .Include(x => x.Managements)
         .ThenInclude(m => m.Department)
     .Include(x => x.Managements)
         .ThenInclude(m => m.UsingStaff)
     .Include(x => x.Managements)
         .ThenInclude(m => m.Storage)
     .Include(x => x.Files)
         .ThenInclude(f => f.UploadFile)
     .ToListAsync();

        var mapped = _mapper.Map<List<EquipmentViewModel>>(results);
        return mapped;
    }
}