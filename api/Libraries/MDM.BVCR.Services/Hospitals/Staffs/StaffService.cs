using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Services.Files;
using MDM.BVCR.Services.Identity.Roles;
using MDM.BVCR.Utility.Enums.Files;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Quartz.Util;

namespace MDM.BVCR.Services.Hospitals.Staffs;

public class StaffService : MDMBaseService, IStaffService
{
    private readonly IRepository<Staff> _repository;
    private readonly IRepository<Department> _departmentRepository;
    private readonly IRepository<Position> _positionRepository;
    private readonly IRepository<UploadFile> _uploadFileRepository;
    private readonly IRoleService _roleService;
    private readonly Guid _currentUserId;
    private readonly IUploadFileService _uploadFileService;

    public StaffService(
        IRepository<Staff> repository,
        IRepository<Department> departmentRepository,
        IRepository<Position> positionRepository, IRoleService roleService,
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper, IUploadFileService uploadFileService,
        IRepository<UploadFile> uploadFileRepository) : base(httpContextAccessor, userRepository, mapper)
    {
        _repository = repository;
        _departmentRepository = departmentRepository;
        _positionRepository = positionRepository;
        _roleService = roleService;
        _currentUserId = GetCurrentUserId();
        _uploadFileService = uploadFileService;
        _uploadFileRepository = uploadFileRepository;
    }

    public async Task<IQueryable<StaffViewModel>> GetAll()
    {
        var staffs = await Task.Run(() => _repository.QueryableAsNoTracking()
            .Include(x => x.Department)
            .Include(x => x.Department.Hospital)
            .Include(x => x.Group)
            .Include(x => x.Position)
            .Include(x => x.User)
            .Where(x => !x.Delete));

        return staffs.ProjectTo<StaffViewModel>(_mapper.ConfigurationProvider);
    }

    public async Task<StaffViewModel> GetStaffByUserId(Guid userId)
    {
        var staff = await _repository.Queryable().Include(x => x.Department)
            .Include(x => x.Department.Hospital)
            .Include(x => x.Group)
            .Include(x => x.Position)
            .Include(x => x.User)
            .Where(x => x.User.Id.Equals(userId))
            .FirstOrDefaultAsync();

        return _mapper.Map<Staff, StaffViewModel>(staff);
    }

    public async Task<Staff> Add(PostStaffViewModel model)
    {
        var department = await _departmentRepository.FindAsync(model.DepartmentId);
        if (department == null || department.Delete)
        {
            throw new Exception("Khoa/phòng không tồn tại trong hệ thống.");
        }

        var position = await _positionRepository.FindAsync(model.PositionId);
        if (position == null || position.Delete)
        {
            throw new Exception("Chức vụ không tồn tại trong hệ thống.");
        }

        if (_repository.Queryable().Any(x => x.Delete == false && x.Code.Trim() == model.Code.Trim()))
        {
            throw new Exception("Mã nhân viên đã tồn tại trong hệ thống.");
        }
        // Kiểm tra tài khoản liên kết (nếu có)
        if (model.UserId != null)
        {
            var user = await _userRepository.FindAsync(model.UserId);
            if (user == null)
                throw new Exception($"Không tìm thấy tài khoản có ID {model.UserId} trong hệ thống!");

            if (_repository.Queryable().Any(x => x.Delete == false && x.UserId == model.UserId))
                throw new Exception("Tài khoản này đã được sử dụng cho nhân viên khác.");
        }

        var newData = _mapper.Map<PostStaffViewModel, Staff>(model);
        newData.CreatorId = _currentUserId;

        if (model.File != null)
        {
            var image = await _uploadFileService.Add(new PostUploadFileViewModel
            {
                Summary = $"Ảnh đại diện của {model.Name}",
                Type = UploadFileType.Avatar,
                IsUsing = true,
                File = model.File
            });

            newData.Image = Path.Combine(image.Path, image.Name);
        }

        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();

        if (model.UserId != null)
        {
            var user = await _userRepository.FindAsync(model.UserId);
            if (user != null)
            {
                var listRoleNamesIsDefault = await _roleService.GetRoleNamesIsDefault();
                await _roleService.UpdateUserRole(user.Id, listRoleNamesIsDefault);
            }
        }
        return newData;
    }

    public async Task<bool> Update(Guid id, PostStaffViewModel model)
    {
        var department = await _departmentRepository.FindAsync(model.DepartmentId);
        if (department == null || department.Delete)
        {
            throw new Exception("Khoa/phòng không tồn tại trong hệ thống.");
        }

        var position = await _positionRepository.FindAsync(model.PositionId);
        if (position == null || position.Delete)
        {
            throw new Exception("Chức vụ không tồn tại trong hệ thống.");
        }

        if (_repository.Queryable().Any(x => x.Delete == false && x.Id != id && x.Code.Trim() == model.Code.Trim()))
        {
            throw new Exception("Mã nhân viên đã tồn tại trong hệ thống.");
        }

        var data = await _repository.FindAsync(id);
        if (data is not { Delete: false }) throw new Exception($"Không tìm thấy nhân viên có ID {id} trong hệ thống!");
        data = _mapper.Map(model, data);

        if (model.File != null)
        {
            var image = await _uploadFileService.Add(new PostUploadFileViewModel
            {
                Summary = $"Ảnh đại diện của {model.Name}",
                Type = UploadFileType.Avatar,
                IsUsing = true,
                File = model.File
            });

            data.Image = Path.Combine(image.Path, image.Name);
        }

        data.UpdateDate = DateTime.Now;
        data.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(data);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<bool> Delete(Guid id)
    {
        var staff = await _repository.Queryable().Include(x => x.User).FirstOrDefaultAsync(x => x.Id.Equals(id));
        if (staff == null) return false;
        var userId = staff.UserId;

        staff.Delete = true;
        staff.UserId = null;
        staff.DeleteDate = DateTime.Now;
        staff.DeletorId = _currentUserId;

        _userRepository.DeleteById(userId);
        await _repository.UpdateAsync(staff);
        await _repository.SaveNowAsync();
        return true;
    }

    public async Task<StaffViewModel> UpdateInfo(Guid id, UpdateStaffInfoViewModel model)
    {
        // Tìm dữ liệu nhân viên
        var data = await _repository.Queryable()
        .Include(x => x.Department)
        .ThenInclude(d => d.Hospital)
        .Include(x => x.Group)
        .Include(x => x.Position)
        .Include(x => x.User)
        .FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (data is not { Delete: false })
        {
            throw new Exception("Dữ liệu không tồn tại trong hệ thống.");
        }
        var user = await _userRepository.FindAsync(data.UserId);
        if (user == null)
        {
            throw new Exception("Người dùng không tồn tại trong hệ thống.");
        }
        user.PhoneNumber = model.PhoneNumber;

        // Xử lý ảnh đại diện nếu có dữ liệu trong `File`
        if (!string.IsNullOrWhiteSpace(model.File))
        {
            // Xóa ảnh cũ nếu có
            var oldImageName = Path.GetFileName(data.Image);
            var oldImage = await _uploadFileRepository.QueryableAsNoTracking()
                .FirstOrDefaultAsync(x => !x.Delete && x.Name == oldImageName);

            if (oldImage != null)
            {
                await _uploadFileService.Delete(oldImage.Id);
            }
            // Lưu thông tin file mới
            var image = await _uploadFileService.Add(new PostUploadFileViewModel
            {
                Summary = $"Ảnh đại diện của {data.Name}",
                Type = UploadFileType.Avatar,
                IsUsing = true,
                FileBase64 = model.File,
            });

            data.Image = Path.Combine(image.Path, image.Name);
        }

        data.UpdateDate = DateTime.Now;
        data.UpdatorId = _currentUserId;

        await _userRepository.UpdateAsync(user);
        await _repository.UpdateAsync(data);
        await _repository.SaveNowAsync();

        return _mapper.Map<StaffViewModel>(data);
    }

    public async Task<bool> LinkUser(Guid staffId, Guid userId)
    {
        var staff = await _repository.FindAsync(staffId);
        if (staff == null)
            throw new Exception($"Không tìm thấy nhân viên với ID {staffId} trong hệ thống.");

        var user = await _userRepository.FindAsync(userId);
        if (user == null)
            throw new Exception($"Không tìm thấy tài khoản với ID {userId} trong hệ thống.");

        // Check nếu staff đã có user
        if (staff.UserId != null && staff.UserId != Guid.Empty)
            throw new Exception("Nhân viên này đã được liên kết với tài khoản khác.");

        // Check nếu user đã được gán cho staff khác
        if (_repository.Queryable().Any(x => x.UserId == userId && !x.Delete))
            throw new Exception("Tài khoản này đã được liên kết với nhân viên khác.");

        staff.UserId = userId;
        staff.UpdatorId = _currentUserId;
        staff.UpdateDate = DateTime.Now;

        await _repository.UpdateAsync(staff);
        await _repository.SaveNowAsync();

        return true;
    }

}