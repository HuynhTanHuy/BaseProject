using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Utility.Enums.Files;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MDM.BVCR.Utility.FileUtils;

namespace MDM.BVCR.Services.Files;

public class UploadFileService : MDMBaseService, IUploadFileService
{
    private readonly IRepository<UploadFile> _repository;
    private readonly IRepository<EquipmentFile> _equipmentFileRepository;
    private readonly IRepository<RepairRequestFile> _repairRequestFileRepository;
    private readonly IRepository<LiquidationFile> _liquidationFileRepository;
    private readonly IWebHostEnvironment _env;
    private const long FileSize = 50 * 1024 * 1024; // 50MB
    private readonly Guid _currentUserId;

    public UploadFileService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<UploadFile> repository,
        IWebHostEnvironment env,
        IRepository<EquipmentFile> equipmentFileRepository,
        IRepository<RepairRequestFile> repairRequestFileRepository,
        IRepository<LiquidationFile> liquidationFileRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _currentUserId = GetCurrentUserId();
        _env = env;
        _repository = repository;
        _equipmentFileRepository = equipmentFileRepository;
        _repairRequestFileRepository = repairRequestFileRepository;
        _liquidationFileRepository = liquidationFileRepository;
    }

    //public async Task<UploadFile> Add(PostUploadFileViewModel model)
    //{
    //    if (model?.File == null)
    //    {
    //        throw new Exception("Không có file nào gửi lên server!");
    //    }

    //    if (model.File.Length > FileSize)
    //    {
    //        throw new Exception("File không được quá 10MB!");
    //    }

    //    var uploadDirectory = Path.Combine("uploads", DateTime.Now.ToString("yy"), DateTime.Now.ToString("MM"), DateTime.Now.ToString("dd"));
    //    var uploadPath = Path.Combine(_env.WebRootPath, uploadDirectory);
    //    if (!Directory.Exists(uploadPath))
    //        Directory.CreateDirectory(uploadPath);

    //    var newData = _mapper.Map<PostUploadFileViewModel, UploadFile>(model);
    //    newData.Extension = Path.GetExtension(model.File.FileName);
    //    newData.Name = Guid.NewGuid() + newData.Extension;
    //    newData.Path = uploadDirectory;
    //    newData.CreatorId = _currentUserId;

    //    await _repository.AddAsync(newData);

    //    var filePath = Path.Combine(uploadPath, newData.Name);
    //    await using (var stream = File.Create(filePath))
    //    {
    //        await model.File.CopyToAsync(stream);
    //    }

    //    await _repository.SaveNowAsync();
    //    return newData;
    //}
    public async Task<UploadFile> Add(PostUploadFileViewModel model)
    {
        if (model == null)
        {
            throw new Exception("Dữ liệu upload không hợp lệ!");
        }
        string uploadDirectory = model.Type switch
        {
            UploadFileType.ErrorExpression => Path.Combine("uploads/repairs", DateTime.Now.ToString("yy"), DateTime.Now.ToString("MM"), DateTime.Now.ToString("dd")),
            UploadFileType.Avatar => Path.Combine("uploads/avatars"),
            UploadFileType.Liquidation => Path.Combine("uploads/liquidations", DateTime.Now.ToString("yy"), DateTime.Now.ToString("MM"), DateTime.Now.ToString("dd")),
            _ => Path.Combine("uploads/files", DateTime.Now.ToString("yy"), DateTime.Now.ToString("MM"), DateTime.Now.ToString("dd"))
        };

        var uploadPath = Path.Combine(_env.WebRootPath, uploadDirectory);
        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        var newData = _mapper.Map<PostUploadFileViewModel, UploadFile>(model);
        string fileName;
        string filePath;

        if (model.File != null) // Dùng IFormFile
        {
            if (model.File.Length > FileSize)
            {
                throw new Exception("File không được quá 50MB!");
            }

            newData.Extension = Path.GetExtension(model.File.FileName);
            fileName = $"{Guid.NewGuid()}{newData.Extension}";
            filePath = Path.Combine(uploadPath, fileName);

            await using var stream = File.Create(filePath);
            await model.File.CopyToAsync(stream);
        }
        else if (!string.IsNullOrWhiteSpace(model.FileBase64)) // Dùng Base64
        {
            try
            {
                var base64 = model.FileBase64.Trim();

                // Nếu chuỗi có prefix dạng "data:...;base64," thì cắt bỏ
                var cleanedBase64 = base64.Contains(",") ? base64[(base64.IndexOf(",") + 1)..] : base64;
                var fileData = Convert.FromBase64String(cleanedBase64);

                // Tự động detect extension
                newData.Extension = ConvertFile.DetectFileExtension(fileData, base64);

                fileName = $"{Guid.NewGuid()}{newData.Extension}";
                filePath = Path.Combine(uploadPath, fileName);

                await File.WriteAllBytesAsync(filePath, fileData);
            }
            catch (FormatException)
            {
                throw new Exception("Chuỗi Base64 không hợp lệ!");
            }
        }
        else
        {
            throw new Exception("Không có file hợp lệ để upload!");
        }

        // Lưu thông tin file vào cơ sở dữ liệu
        newData.Name = fileName;
        newData.Path = uploadDirectory;
        newData.CreatorId = _currentUserId;

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();
        return newData;
    }

    public async Task<List<UploadFile>> AddMultiple(PostUploadFilesViewModel model, Guid equipmentId)
    {
        if (model?.Files == null || !model.Files.Any())
        {
            throw new Exception("Không có file nào gửi lên server!");
        }
        if (model.Files.Count() > 1 && model.IsMain)
        {
            throw new Exception("Chỉ được chọn 01 ảnh chính!");
        }
        var uploadedFiles = new List<UploadFile>();
        var uploadDirectory = Path.Combine("uploads/equipments", equipmentId.ToString());

        var uploadPath = Path.Combine(_env.WebRootPath, uploadDirectory);
        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        foreach (var file in model.Files)
        {
            if (file.Length > FileSize)
            {
                throw new Exception($"File {file.FileName} không được quá 50MB!");
            }
            var newData = new UploadFile
            {
                Extension = Path.GetExtension(file.FileName),
                Name = Guid.NewGuid() + Path.GetExtension(file.FileName),
                Path = uploadDirectory,
                CreatorId = _currentUserId,
                IsMain=model.IsMain,
                IsUsing=model.IsUsing,
                Type=model.Type,
                Summary=model.Summary,
            };

            await _repository.AddAsync(newData);
            uploadedFiles.Add(newData);

            var filePath = Path.Combine(uploadPath, newData.Name);
            await using (var stream = File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }
        }
        await _repository.SaveNowAsync();
        return uploadedFiles;
    }
    public async Task<bool> Delete(Guid id)
    {
        var file = await _repository.FindAsync(id);
        if (file is not { Delete: false }) return false;
        var fullPath = Path.Combine(_env.WebRootPath, file.Path, file.Name);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        file.Delete = true;
        file.DeleteDate = DateTime.Now;
        file.DeletorId = _currentUserId;
        await _repository.UpdateAsync(file);
        await _repository.SaveNowAsync();
        return true;
    }
    public async Task<bool> DeleteMultiple(List<Guid> ids)
    {
        var files = await _repository.Queryable()
            .Where(x => ids.Contains(x.Id) && !x.Delete)
            .ToListAsync();

        if (!files.Any()) return false;

        foreach (var file in files)
        {
            var fullPath = Path.Combine(_env.WebRootPath, file.Path, file.Name);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            file.Delete = true;
            file.DeleteDate = DateTime.Now;
            file.DeletorId = _currentUserId;
        }

        await _repository.UpdateRangeAsync(files);
        await _repository.SaveNowAsync();

        return true;
    }

    public async Task<IQueryable<UploadFileViewModel>> GetAllForEquipment(Guid id)
    {
        var files = await Task.Run(() => _equipmentFileRepository.QueryableAsNoTracking()
            .Include(x => x.UploadFile)
            .ThenInclude(x => x.Creator)
            .Where(x => !x.UploadFile.Delete && x.EquipmentId == id)
            .Select(x => x.UploadFile));

        return files.ProjectTo<UploadFileViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<IQueryable<UploadFileViewModel>> GetAllForRepairRequest(Guid id)
    {
        var files = await Task.Run(() => _repairRequestFileRepository.QueryableAsNoTracking()
            .Include(x => x.UploadFile)
            .ThenInclude(x => x.Creator)
            .Where(x => !x.UploadFile.Delete && x.RepairRequestId == id)
            .Select(x => x.UploadFile));

        return files.ProjectTo<UploadFileViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<IQueryable<UploadFileViewModel>> GetAllForLiquidation(Guid id)
    {
        var files = await Task.Run(() => _liquidationFileRepository.QueryableAsNoTracking()
            .Include(x => x.UploadFile)
            .ThenInclude(x => x.Creator)
            .Where(x => !x.UploadFile.Delete && x.LiquidationId == id)
            .Select(x => x.UploadFile));

        return files.ProjectTo<UploadFileViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<UploadFileViewModel> Get(Guid id)
    {
        var file = await _repository.FindAsync(id);
        if (file == null || file.Delete)
        {
            throw new Exception("File không tồn tại trong hệ thống!");
        }
        return _mapper.Map<UploadFile, UploadFileViewModel>(file);
    }

    public async Task<bool> Update(Guid id, PostUploadFileViewModel model)
    {
        var file = await _repository.FindAsync(id);
        if (file is not { Delete: false }) return false;
        file = _mapper.Map(model, file);

        file.UpdateDate = DateTime.Now;
        file.UpdatorId = _currentUserId;
        await _repository.UpdateAsync(file);
        await _repository.SaveNowAsync();
        return true;

    }
}