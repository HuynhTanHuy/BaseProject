using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Files;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Files;
using MDM.BVCR.Utility.Enums.Storages;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Storages.Liquidations;

public class LiquidationService : MDMBaseService, ILiquidationService
{
    private readonly Guid _currentUserId;
    private readonly IRepository<Liquidation> _repository;
    private readonly IRepository<LiquidationEquipment> _liquidationEquipmentRepository;
    private readonly IRepository<LiquidationFile> _liquidationFileRepository;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IUploadFileService _uploadFileService;

    public LiquidationService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<Liquidation> repository,
        IUploadFileService uploadFileService,
        IRepository<LiquidationEquipment> liquidationEquipmentRepository,
        IRepository<LiquidationFile> liquidationFileRepository,
        IRepository<Equipment> equipmentRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _currentUserId = GetCurrentUserId();
        _repository = repository;
        _liquidationEquipmentRepository = liquidationEquipmentRepository;
        _liquidationFileRepository = liquidationFileRepository;
        _equipmentRepository = equipmentRepository;
        _uploadFileService = uploadFileService;
    }

    public async Task<Liquidation> Add(PostLiquidationViewModel model)
    {
        var existCode = _repository.QueryableAsNoTracking().Any(x => x.Code.ToLower() == model.Code.ToLower() && !x.Delete);
        if (existCode)
        {
            throw new Exception($"Mã thanh lý {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = _repository.QueryableAsNoTracking().Any(x => x.Name.ToLower() == model.Name.ToLower() && !x.Delete);
        if (existName)
        {
            throw new Exception($"Tên thanh lý {model.Name} đã tồn tại trong hệ thống!");
        }

        var newData = _mapper.Map<PostLiquidationViewModel, Liquidation>(model);
        newData.Status = LiquidationStatus.Status1;
        newData.CreatorId = _currentUserId;

        if (newData.Equipments is { Count: > 0 })
        {
            foreach (var item in newData.Equipments)
            {
                item.LiquidationId = newData.Id;
            }

            var liquidationEquipmentIds = model.Equipments.Select(x => x.EquipmentId).ToList();
            var equipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => liquidationEquipmentIds.Contains(x.Id)).ToListAsync();
            equipments.ForEach(x =>
            {
                x.IsPending = true;
                x.UpdatorId = _currentUserId;
                x.UpdateDate = DateTime.Now;
            });

            await _equipmentRepository.UpdateRangeAsync(equipments);
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }
    public async Task<bool> AddFiles(Guid id, PostLiquidationFileViewModel model)
    {
        var liquidation = await _repository.FindAsync(id);
        if (liquidation == null || liquidation.Delete ||
            liquidation.Status == LiquidationStatus.Status12)
            return false;

        if (model.Files == null || !model.Files.Any())
            return true;

        var uploadedFileIds = new List<Guid>();

        
        foreach (var base64File in model.Files)
        {
            if (!string.IsNullOrWhiteSpace(base64File))
            {
                var uploadedFile = await _uploadFileService.Add(
                    new PostUploadFileViewModel
                    {
                        Summary = $"Tài liệu thanh lý {liquidation.Code}",
                        Type = UploadFileType.Liquidation,
                        IsUsing = true,
                        FileBase64 = base64File
                    });

                uploadedFileIds.Add(uploadedFile.Id);
            }
        }

        foreach (var uploadFileId in uploadedFileIds)
        {
            await _liquidationFileRepository.AddAsync(new LiquidationFile
            {
                LiquidationId = id,
                UploadFileId = uploadFileId
            });
        }

        await _liquidationFileRepository.SaveNowAsync();
        return true;
    }




    //public async Task<bool> AddFiles(Guid id, List<Guid> fileIds)
    //{
    //    var liquidation = await _repository.FindAsync(id);
    //    if (liquidation == null || liquidation.Delete || liquidation.Status == LiquidationStatus.Status12)
    //        return false;
    //    var liquidateFiles = fileIds.Select(x => new LiquidationFile
    //    {
    //        LiquidationId = id,
    //        UploadFileId = x
    //    }).ToList();

    //    await _liquidationFileRepository.UpdateRangeAsync(liquidateFiles);
    //    await _liquidationFileRepository.SaveNowAsync();
    //    return true;

    //}

    //public async Task<bool> Delete(Guid id)
    //{
    //    var liquidation = await _repository.FindAsync(id);
    //    if (liquidation == null || liquidation.Delete || liquidation.Status != LiquidationStatus.Status1)
    //        return false;
    //    liquidation.Delete = true;
    //    liquidation.DeleteDate = DateTime.Now;
    //    liquidation.DeletorId = _currentUserId;

    //    await _repository.UpdateAsync(liquidation);
    //    await _repository.SaveNowAsync();
    //    return true;

    public async Task<bool> Delete(Guid id)
    {
        var liquidation = await _repository.FindAsync(id);
        if (liquidation == null || liquidation.Delete || liquidation.Status != LiquidationStatus.Status1)
            return false;
        var liquidationEquipmentIds = await _liquidationEquipmentRepository
            .QueryableAsNoTracking()
            .Where(x => x.LiquidationId == id)
            .Select(x => x.EquipmentId)
            .ToListAsync();

        if (liquidationEquipmentIds.Any())
        {
            var equipments = await _equipmentRepository
                .QueryableAsNoTracking()
                .Where(x => liquidationEquipmentIds.Contains(x.Id))
                .ToListAsync();

            equipments.ForEach(x =>
            {
                x.IsPending = false;
                x.Status = EquipmentStatus.Status1;
                x.UpdatorId = _currentUserId;
                x.UpdateDate = DateTime.Now;
            });

            await _equipmentRepository.UpdateRangeAsync(equipments);
        }

        liquidation.Delete = true;
        liquidation.DeleteDate = DateTime.Now;
        liquidation.DeletorId = _currentUserId;

        await _repository.UpdateAsync(liquidation);
        await _repository.SaveNowAsync();

        return true;
    }


    public async Task<IQueryable<LiquidationViewModel>> GetAll()
    {
        var liquidations = await Task.Run(() => _repository.Queryable()
            .Include(x => x.DepartmentLeader)
            .Include(x => x.LiquidationType)
            .Include(x => x.Files).ThenInclude(y => y.UploadFile).ThenInclude(x => x.Creator)
            .Where(x => !x.Delete));

        return liquidations.ProjectTo<LiquidationViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<bool> HandOver(Guid id)
    {
        var liquidation = await _repository.FindAsync(id);
        if (liquidation == null || liquidation.Delete || liquidation.Status == LiquidationStatus.Status12)
            return false;
        var liquidateEquipments = await _liquidationEquipmentRepository.QueryableAsNoTracking().Where(x => x.LiquidationId == id).ToListAsync();
        liquidateEquipments.ForEach(x => x.IsHandedOver = true);

        await _liquidationEquipmentRepository.UpdateRangeAsync(liquidateEquipments);
        await _liquidationEquipmentRepository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Liquidate(Guid id, List<PostLiquidationEquipmentViewModel> models)
    {
        var liquidation = await _repository.FindAsync(id);
        if (liquidation == null || liquidation.Delete || liquidation.Status == LiquidationStatus.Status12)
            return false;
        var liquidateEquipments = await _liquidationEquipmentRepository.QueryableAsNoTracking().Where(x => x.LiquidationId == id).ToListAsync();
        liquidateEquipments = liquidateEquipments.Join(models, x => x.EquipmentId, y => y.EquipmentId,
            (x, y) => {
                x.QuotePrice = y.QuotePrice;
                x.SelectedPrice = y.SelectedPrice;
                x.Note = y.Note;
                return x;
            }).ToList();

        await _liquidationEquipmentRepository.UpdateRangeAsync(liquidateEquipments);
        await _liquidationEquipmentRepository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Update(Guid id, PostLiquidationViewModel model)
    {
        var existCode = _repository.QueryableAsNoTracking().Any(x => x.Id != id && x.Code.ToLower() == model.Code.ToLower() && !x.Delete);
        if (existCode)
        {
            throw new Exception($"Mã thanh lý {model.Code} đã tồn tại trong hệ thống!");
        }

        var existName = _repository.QueryableAsNoTracking().Any(x => x.Id != id && x.Name.ToLower() == model.Name.ToLower() && !x.Delete);
        if (existName)
        {
            throw new Exception($"Tên thanh lý {model.Name} đã tồn tại trong hệ thống!");
        }

        var liquidation = await _repository.FindAsync(id);
        if (liquidation == null || liquidation.Delete || liquidation.Status != LiquidationStatus.Status1)
            return false;
        {
            liquidation = _mapper.Map(model, liquidation);
            liquidation.UpdatorId = _currentUserId;
            liquidation.UpdateDate = DateTime.Now;
            await _repository.UpdateAsync(liquidation);

            var oldEquipmentIds = await _liquidationEquipmentRepository.GetAll().Where(x => x.LiquidationId == id).Select(x => x.Id).ToListAsync();
            foreach (var oldNoteEquipmentId in oldEquipmentIds)
            {
                _liquidationEquipmentRepository.DeleteById(oldNoteEquipmentId);
            }

            var equipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => oldEquipmentIds.Contains(x.Id)).ToListAsync();
            equipments.ForEach(x => x.IsPending = false);

            if (liquidation.Equipments is { Count: > 0 })
            {
                liquidation.Equipments = liquidation.Equipments.Select(x =>
                {
                    x.LiquidationId = id;
                    return x;
                }).ToList();
                    
                var liquidationEquipmentIds = liquidation.Equipments.Select(x => x.Id).ToList();
                var newEquipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => liquidationEquipmentIds.Contains(x.Id)).ToListAsync();

                var mapEquipments = equipments.ToDictionary(item => item.Id, item => item);
                foreach (var newEquipment in newEquipments)
                {
                    if (mapEquipments.TryGetValue(newEquipment.Id, out var itemEquipment))
                    {
                        itemEquipment.IsPending = true;
                    }
                }

                equipments = [.. mapEquipments.Values, .. newEquipments.Where(x => !mapEquipments.ContainsKey(x.Id))];
            }

            await _equipmentRepository.UpdateRangeAsync(equipments);
            await _liquidationEquipmentRepository.AddRangeAsync([.. liquidation.Equipments]);
            await _repository.SaveNowAsync();
            return true;
        }
    }

    public async Task<bool> UpdateStatus(Guid id, UpdateStatusLiquidationViewModel model)
    {
        var liquidation = await _repository.FindAsync(id);
        if (liquidation == null || liquidation.Delete || liquidation.Status == LiquidationStatus.Status12)
            return false;
        liquidation.Status = model.Status;
        liquidation.UpdateDate = DateTime.Now;
        liquidation.UpdatorId = _currentUserId;

        switch (model.Status)
        {
            case LiquidationStatus.Status3:
            {
                liquidation.DepartmentLeaderConfirmationDate = model.DepartmentLeaderConfirmationDate;
                liquidation.DepartmentLeaderId = model.DepartmentLeaderId;

                var liquidationEquipmentIds = await _liquidationEquipmentRepository.QueryableAsNoTracking()
                    .Where(x => x.LiquidationId == id)
                    .Select(x => x.EquipmentId).ToListAsync();
                var equipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => liquidationEquipmentIds.Contains(x.Id)).ToListAsync();
                equipments.ForEach(x =>
                {
                    x.Status = EquipmentStatus.Status5;
                    x.IsPending = false;
                    x.UpdatorId = _currentUserId;
                    x.UpdateDate = DateTime.Now;
                });

                await _equipmentRepository.UpdateRangeAsync(equipments);
                break;
            }

            case LiquidationStatus.Status4:
            {
                liquidation.RejectionReason = model.RejectionReason;
                liquidation.RejectionDate = model.RejectionDate;

                var liquidationEquipmentIds = await _liquidationEquipmentRepository.QueryableAsNoTracking()
                    .Where(x => x.LiquidationId == id)
                    .Select(x => x.EquipmentId).ToListAsync();
                var equipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => liquidationEquipmentIds.Contains(x.Id)).ToListAsync();
                equipments.ForEach(x => { 
                    x.IsPending = false;
                    x.UpdatorId = _currentUserId;
                    x.UpdateDate = DateTime.Now;
                });

                await _equipmentRepository.UpdateRangeAsync(equipments);
                break;
            }

            case LiquidationStatus.Status5: 
            {
                liquidation.HospitalLeaderConfirmationDate = model.HospitalLeaderConfirmationDate;
                break;
            }

            case LiquidationStatus.Status6:
            {
                liquidation.SendingToTheMinistryDate = model.SendingToTheMinistryDate;
                break;
            }

            case LiquidationStatus.Status7:
            {
                liquidation.MinistryApprovalDate = model.MinistryApprovalDate;
                break;
            }

            case LiquidationStatus.Status8:
            {
                liquidation.CouncilEstablishmentDate = model.CouncilEstablishmentDate;
                liquidation.LiquidationCouncil = model.LiquidationCouncil;
                break;
            }

            case LiquidationStatus.Status9:
            {
                liquidation.ValuationDate = model.ValuationDate;
                break;
            }

            case LiquidationStatus.Status10:
            {
                liquidation.ContractDate = model.ContractDate;
                break;
            }

            case LiquidationStatus.Status11:
            {
                liquidation.HandoverDate = model.HandoverDate;
                liquidation.ContractLiquidationDate = model.ContractLiquidationDate;
                break;
            }

            case LiquidationStatus.Status12:
            {
                var liquidationEquipmentIds = await _liquidationEquipmentRepository.QueryableAsNoTracking()
                    .Where(x => x.LiquidationId == id)
                    .Select(x => x.EquipmentId).ToListAsync();
                var equipments = await _equipmentRepository.QueryableAsNoTracking().Where(x => liquidationEquipmentIds.Contains(x.Id)).ToListAsync();
                equipments.ForEach(x => x.Status = EquipmentStatus.Status6);

                await _equipmentRepository.UpdateRangeAsync(equipments);
                break;
            }
            case LiquidationStatus.Status1:
            case LiquidationStatus.Status2:
                break;
        }

        await _repository.UpdateAsync(liquidation);
        await _repository.SaveNowAsync();
        return true;
    }
}