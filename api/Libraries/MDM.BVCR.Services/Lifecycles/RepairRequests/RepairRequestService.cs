using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Identity;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Background.Jobs;
using MDM.BVCR.Services.Files;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using MDM.BVCR.Services.Resolvers;
using MDM.BVCR.Utility.Constants;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Files;
using MDM.BVCR.Utility.Enums.Lifecycles;
using MDM.BVCR.Utility.Enums.Notification;
using MDM.BVCR.Utility.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Quartz.Util;
using System.Security.Claims;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using MDM.BVCR.Utility.FileUtils;

namespace MDM.BVCR.Services.Lifecycles.RepairRequests;

public class RepairRequestService : MDMBaseService, IRepairRequestService
{
    private readonly Guid _currentUserId;
    private readonly IRepository<RepairRequest> _repository;
    private readonly IRepository<RepairRequestFile> _repairRequestFileRepository;
    private readonly IRepository<Equipment> _equipmentRepository;
    private readonly IRepository<Notification> _notificationRepository;
    private readonly IRepository<Staff> _staffRepository;
    private readonly IRepository<IdentityUserRole<Guid>> _userRoleRepository;
    private readonly IRepository<EquipmentManagement> _equipmentManagementRepository;
    private readonly IBackgroundTaskQueue _backgroundTaskQueue;
    private readonly IUploadFileService _uploadFileService;
    private readonly DocumentUriResolver _resolverService;
    private readonly ILifecycleService _lifecycleService;
    private readonly IRepository<UploadFile> _uploadFileRepository;

    public RepairRequestService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper,
        IRepository<RepairRequest> repository,
        IRepository<RepairRequestFile> repairRequestFileRepository,
        IRepository<Notification> notificationRepository,
        IRepository<Staff> staffRepository,
        IRepository<IdentityUserRole<Guid>> userRoleRepository,
        IRepository<EquipmentManagement> equipmentManagementRepository,
        IRepository<Equipment> equipmentRepository,
        IUploadFileService uploadFileService,
        DocumentUriResolver resolverService,
        ILifecycleService lifecycleService,
        IRepository<UploadFile> uploadFileRepository,
    IBackgroundTaskQueue backgroundTaskQueue) : base(httpContextAccessor, userRepository, mapper)
    {
        _currentUserId = GetCurrentUserId();
        _repository = repository;
        _repairRequestFileRepository = repairRequestFileRepository;
        _notificationRepository = notificationRepository;
        _staffRepository = staffRepository;
        _userRoleRepository = userRoleRepository;
        _equipmentManagementRepository = equipmentManagementRepository;
        _equipmentRepository = equipmentRepository;
        _backgroundTaskQueue = backgroundTaskQueue;
        _uploadFileService = uploadFileService;
        _resolverService = resolverService;
        _lifecycleService = lifecycleService;
        _uploadFileRepository = uploadFileRepository;
    }
    public async Task<IQueryable<RepairRequestViewModel>> GetAll()
    {
        var repairRequests = await _repository.QueryableAsNoTracking()
            .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(x => x.UploadFile)
            .Include(x => x.CreationStaff).ThenInclude(x => x.Department)
            .Include(x => x.Receiver)
            .Include(x => x.Assigner)
            .Include(x => x.SurveyEngineer)
            .Include(x => x.Plannings)
            .Include(x => x.Files).ThenInclude(y => y.UploadFile).ThenInclude(x => x.Creator)
            .Where(x => !x.Delete).OrderByDescending(x => x.CreateDate)
            .ToListAsync();

        var role = GetRolesOfCurrentUser();

        var repairRequestViewModels = repairRequests.Select(repairRequest =>
        {
            var lastPlanning = repairRequest.Plannings?.LastOrDefault();
            var viewModel = _mapper.Map<RepairRequestViewModel>(repairRequest);
            viewModel.RepairButton = _lifecycleService.GetVisibleRepairButtons
            (
                role,
                repairRequest.Status,
                repairRequest.Review,
                lastPlanning?.Status,
                lastPlanning?.Solution
            ).ToString();
            return viewModel;
        });

        return repairRequestViewModels.AsQueryable();

        //       var repairRequests = await Task.Run(() => _repository.QueryableAsNoTracking()
        //    .Include(x => x.Equipment)
        //    .ThenInclude(x => x.Files)
        //    .ThenInclude(x => x.UploadFile)
        //    .Include(x => x.CreationStaff)
        //    .Include(x => x.CreationStaff.Department).Include(x => x.Receiver)
        //.Include(x => x.Assigner)
        //.Include(x => x.SurveyEngineer)
        //.Include(x => x.Files).ThenInclude(y => y.UploadFile).ThenInclude(x => x.Creator)
        //.Where(x => !x.Delete)); 
        //       return _mapper.Map<List<RepairRequest>, List<RepairRequestViewModel>>([.. repairRequests]).AsQueryable();
    }


    private string[] GetRolesOfCurrentUser()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null || httpContext.User == null)
            throw new Exception("Người dùng không xác định.");

        var roles = httpContext.User.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToArray();

        return roles;
    }
    private void ValidateFileType(string file, ref int imageCount, ref int videoCount)
    {
        var fileType = ConvertFile.GetFileType(file);

        if (fileType == "image")
        {
            if (imageCount >= 4)
                throw new Exception("Chỉ được phép tải lên tối đa 4 ảnh và  1 video. Vui lòng thử lại.");
            imageCount++;
        }
        else if (fileType == "video")
        {
            if (videoCount >= 1)
                throw new Exception("Chỉ được phép tải lên tối đa 4 ảnh và  1 video. Vui lòng thử lại.");
            videoCount++;
        }
        else
        {
            throw new Exception("Loại file không được hỗ trợ. Vui lòng thử lại.");
        }
    }

    public async Task<RepairRequestViewModel> Add(PostRepairRequestViewModel model)
    {
        var equipment = await _equipmentRepository.FindAsync(model.EquipmentId);
        if (equipment == null) throw new Exception("Thiết bị không tồn tại trong hệ thống!");
        if (equipment.Status != EquipmentStatus.Status1 && equipment.Status != EquipmentStatus.Status2) throw new Exception("Thiết bị đang trong trạng thái " + equipment.Status.GetDescription() + ". Không thể gửi thêm yêu cầu!");
        equipment.Status = EquipmentStatus.Status11;

        var newData = new RepairRequest
        {
            Description = model.Description,
            EquipmentId = model.EquipmentId,
            CreationStaffId = model.CreationStaffId,
            Level = model.Level,
            CreatorId = _currentUserId,
            Status = RepairRequestStatus.Status1,
        };
        var listuploadedFileId = new List<Guid>();
        if (model.Files != null && model.Files.Any())
        {
            var imageCount = 0;
            var videoCount = 0;

            foreach (var file in model.Files)
            {
                if (!string.IsNullOrWhiteSpace(file))
                {
                    ValidateFileType(file, ref imageCount, ref videoCount);
                }
            }
            foreach (var base64File in model.Files)
            {
                if (!string.IsNullOrWhiteSpace(base64File))
                {
                    var fileData = Convert.FromBase64String(base64File);

                    var uploadedFile = await _uploadFileService.Add(new PostUploadFileViewModel
                    {
                        Summary = $"Ảnh báo hỏng của {newData.Id}",
                        Type = UploadFileType.ErrorExpression,
                        IsUsing = true,
                        FileBase64 = base64File,
                    });
                    listuploadedFileId.Add(uploadedFile.Id);
                }
            }
            if (listuploadedFileId.Any())
            {
                foreach (var uploadedFileId in listuploadedFileId)
                {
                    await _repairRequestFileRepository.AddAsync(new RepairRequestFile
                    {
                        UploadFileId = uploadedFileId,
                        RepairRequestId = newData.Id,
                    });
                }
            }
        }
        await _repository.AddAsync(newData);
        await _repository.SaveNowAsync();

        await _equipmentRepository.UpdateAsync(equipment);
        await _equipmentRepository.SaveNowAsync();
        await _repairRequestFileRepository.SaveNowAsync();

        var inLeaderRoleUserIds = await _userRoleRepository.QueryableAsNoTracking()
            .Where(x => x.RoleId == new Guid(RoleConstants.LeaderId))
            .Select(x => x.UserId)
            .ToListAsync();

        var management = await _equipmentManagementRepository.QueryableAsNoTracking()
            .Include(x => x.Management)
            .FirstOrDefaultAsync(x => !x.Delete && x.EquipmentId == model.EquipmentId && x.IsUsing);

        var groupStaffUserIds = await _staffRepository.QueryableAsNoTracking()
            .Where(x => !x.Delete && x.GroupId == management.GroupId && x.UserId.HasValue)
            .Select(x => x.UserId.Value)
            .ToListAsync();

        var inEngineerAndGroupLeaderRoleUserIds = await _userRoleRepository.QueryableAsNoTracking()
            .Where(x => x.RoleId == new Guid(RoleConstants.GroupLeaderId) ||
                        x.RoleId == new Guid(RoleConstants.EngineerId))
            .Select(x => x.UserId)
            .ToListAsync();

        var engineerAndGroupLeaderUserIds = groupStaffUserIds.Intersect(inEngineerAndGroupLeaderRoleUserIds).ToList();

        var userIds = inLeaderRoleUserIds.Union(engineerAndGroupLeaderUserIds).ToList();
        if (management.Management?.UserId != null)
        {
            userIds.Add(management.Management.UserId.Value);
        }


        userIds = userIds.Distinct().ToList();
        if (userIds.Count <= 0) return _mapper.Map<RepairRequestViewModel>(newData);

        var creationStaff = await _staffRepository.QueryableAsNoTracking()
                .Include(x => x.Department)
                .FirstOrDefaultAsync(x => x.Id == model.CreationStaffId);

        var level = model.Level switch
        {
            UrgencyLevel.Level1 => "Khẩn cấp",
            UrgencyLevel.Level2 => "Có thể sử dụng tạm",
            UrgencyLevel.Level3 => "Có thiết bị thay thế tạm thời",
            _ => ""
        };

        var content = "Yêu cầu sửa chữa" +
                      $"\nKhoa: {creationStaff.Department.Name}" +
                      $"\nThiết bị: {equipment.Code} - {equipment.Name}" +
                      $"\nMức độ: {level}";

        var notification = await _notificationRepository.AddAsync(new Notification
        {
            Content = content,
            Type = NotificationType.Type4,
            IsSent = true,
            CreateDate = DateTime.Now
        });

        await _notificationRepository.SaveNowAsync();

        var seenNotifications = userIds.Select(x => new PostSeenNotificationViewModel
        {
            NotificationId = notification.Id,
            UserId = x,
            Content = content
        }).ToList();

        _backgroundTaskQueue.QueueBackgroundWorkItem(async (serviceProvider, _) =>
        {
            var scope = ServiceProviderExtension.CreateScope(serviceProvider);
            var seenNotificationService = scope.ServiceProvider.GetRequiredService<ISeenNotificationService>();
            await seenNotificationService.AddMany(seenNotifications);
        });
        var repairRequest = await _repository.QueryableAsNoTracking()
           .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
           .Include(x => x.CreationStaff)
           .Include(x => x.CreationStaff.Department)
           .Include(x => x.Receiver)
           .Include(x => x.Assigner)
           .Include(x => x.SurveyEngineer)
           .Include(x => x.Files).ThenInclude(y => y.UploadFile).ThenInclude(x => x.Creator).FirstOrDefaultAsync(x => x.Id == newData.Id);

        var result = _mapper.Map<RepairRequestViewModel>(repairRequest);
        return result;
    }


    public async Task<RepairRequestViewModel> Update(Guid id, PostRepairRequestViewModel model)
    {
        var repairRequest = await _repository.Queryable()
            .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
            .Include(x => x.CreationStaff)
            .Include(x => x.CreationStaff.Department)
            .Include(x => x.Receiver)
            .Include(x => x.Assigner)
            .Include(x => x.SurveyEngineer)
            .Include(x => x.Files).ThenInclude(y => y.UploadFile).ThenInclude(x => x.Creator).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
        if (repairRequest is not { Delete: false, Status: RepairRequestStatus.Status1 })
            throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể sửa!");

        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;
        repairRequest.Description = model.Description;
        repairRequest.Level = model.Level;

        var oldFiles = repairRequest.Files.ToList();
        var imageCount = 0;
        var videoCount = 0;

        foreach (var file in model.Files)
        {
            if (!string.IsNullOrWhiteSpace(file))
            {
                ValidateFileType(file, ref imageCount, ref videoCount);
            }
        }

        // Xóa các file không còn trong danh sách mới
        foreach (var file in oldFiles)
        {
            if (!model.Files.Contains(_resolverService.Resolve(file.UploadFile, null, null, null)))
            {
                _repairRequestFileRepository.Delete(file);
            }
        }

        var listUploadedFileId = new List<Guid>();
        if (model.Files != null && model.Files.Any())
        {
            foreach (var fileInput in model.Files)
            {
                if (string.IsNullOrWhiteSpace(fileInput))
                    continue;

                try
                {
                    // Nếu là base64 thật thì mới tạo file mới
                    if (fileInput.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
                        ConvertFile.GetFileType(fileInput) != "unknown" && !fileInput.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
                    {
                        var uploadedFile = await _uploadFileService.Add(new PostUploadFileViewModel
                        {
                            Summary = $"Ảnh báo hỏng của {repairRequest.Id}",
                            Type = UploadFileType.ErrorExpression,
                            IsUsing = true,
                            FileBase64 = fileInput
                        });

                        listUploadedFileId.Add(uploadedFile.Id);
                    }
                    else if (fileInput.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase))
                    {
                        // Nếu chỉ là đường dẫn đã tồn tại => tìm file đã có trong DB
                        var existingFile = await _uploadFileRepository.Queryable()
                            .FirstOrDefaultAsync(f => f.Path != null && fileInput.Contains(f.Path) && fileInput.Contains(f.Name));

                        if (existingFile != null)
                            listUploadedFileId.Add(existingFile.Id);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Bỏ qua file lỗi: {ex.Message}");
                }
            }

            // Gắn các file mới hoặc file cũ có lại vào repairRequest
            if (listUploadedFileId.Any())
            {
                foreach (var uploadedFileId in listUploadedFileId)
                {
                    await _repairRequestFileRepository.AddAsync(new RepairRequestFile
                    {
                        UploadFileId = uploadedFileId,
                        RepairRequestId = repairRequest.Id
                    });
                }
            }
        }

        await _repairRequestFileRepository.SaveNowAsync();
        await _repository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();

        return _mapper.Map<RepairRequestViewModel>(repairRequest);
    }

    public async Task<RepairRequestViewModel> Delete(Guid id)
    {
        var repairRequest = await _repository.Queryable()
          .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
          .Include(x => x.CreationStaff)
          .Include(x => x.CreationStaff.Department)
          .Include(x => x.Receiver)
          .Include(x => x.Assigner)
          .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
        if (repairRequest is not { Status: RepairRequestStatus.Status1 })
            throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể xóa!");

        var equipment = await _equipmentRepository.FindAsync(repairRequest.EquipmentId);
        if (equipment == null) throw new Exception("Thiết bị được báo hỏng không tồn tại trong hệ thống!");
        equipment.Status = EquipmentStatus.Status1;

        repairRequest.Delete = true;
        repairRequest.DeleteDate = DateTime.Now;
        repairRequest.DeletorId = _currentUserId;

        await _repository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();

        await _equipmentRepository.UpdateAsync(equipment);
        await _equipmentRepository.SaveNowAsync();

        return _mapper.Map<RepairRequestViewModel>(repairRequest);
    }

    public async Task<RepairRequestViewModel> Receive(Guid id, ReceiveRepairRequestViewModel model)
    {
        var repairRequest = await _repository.Queryable()
           .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
           .Include(x => x.CreationStaff)
           .Include(x => x.CreationStaff.Department)
           .Include(x => x.Receiver)
           .Include(x => x.Assigner)
           .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
        if (repairRequest is not { Delete: false, Status: RepairRequestStatus.Status1 })
            throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể nhận tiếp!");

        repairRequest.ReceiverId = model.ReceiverId;
        repairRequest.ReceivedDate = DateTime.Now;
        repairRequest.Status = RepairRequestStatus.Status2;
        //repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();

        var creationStaff = await _staffRepository.QueryableAsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == repairRequest.CreationStaffId);
        var departmentUserIds = await _staffRepository.QueryableAsNoTracking()
            .Where(x => !x.Delete && x.DepartmentId == creationStaff.DepartmentId && x.UserId.HasValue)
            .Select(x => x.UserId.Value)
            .ToListAsync();

        var inDepartmentRoleUserIds = await _userRoleRepository.QueryableAsNoTracking()
            .Where(x => x.RoleId == new Guid(RoleConstants.DepartmentId))
            .Select(x => x.UserId)
            .ToListAsync();

        await _notificationRepository.SaveNowAsync();

        var userIds = departmentUserIds.Intersect(inDepartmentRoleUserIds).Distinct().ToList();
        if (userIds.Count > 0)
        {
            var receiver = await _staffRepository.FindAsync(model.ReceiverId);

            var content = "Yêu cầu sửa chữa" +
                          "\nPhòng TTBYT đã tiếp nhận yêu cầu, đang được phân công xử lý" +
                          $"\nNgười nhận: {receiver.Name}" +
                          $"\nKỹ sư khảo sát: {receiver.Name}";

            var notification = await _notificationRepository.AddAsync(new Notification
            {
                Content = content,
                Type = NotificationType.Type4,
                IsSent = true,
                CreateDate = DateTime.Now
            });

            var seenNotifications = userIds.Select(x => new PostSeenNotificationViewModel
            {
                NotificationId = notification.Id,
                UserId = x,
                Content = content
            }).ToList();

            _backgroundTaskQueue.QueueBackgroundWorkItem(async (serviceProvider, _) =>
            {
                var scope = ServiceProviderExtension.CreateScope(serviceProvider);
                var seenNotificationService = scope.ServiceProvider.GetRequiredService<ISeenNotificationService>();
                await seenNotificationService.AddMany(seenNotifications);
            });
        }
        return _mapper.Map<RepairRequestViewModel>(repairRequest);
    }

    public async Task<RepairRequestViewModel> Assign(Guid id, AssignRepairRequestViewModel model)
    {
        var repairRequest = await _repository.Queryable()
            .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
            .Include(x => x.CreationStaff)
            .Include(x => x.CreationStaff.Department)
            .Include(x => x.Receiver)
            .Include(x => x.Assigner)
            .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
        if (repairRequest.Delete || (repairRequest.Status != RepairRequestStatus.Status1 && repairRequest.Status != RepairRequestStatus.Status2))
        {
            throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể phân công!");
        }
        repairRequest.AssignerId = model.AssignerId;
        repairRequest.SurveyEngineerId = model.SurveyEngineerId;
        repairRequest.Status = RepairRequestStatus.Status3;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairRequestViewModel>(repairRequest);
    }

    public async Task<RepairRequestViewModel> Survey(Guid id, SurveyRepairRequestViewModel model)
    {
        var repairRequest = await _repository.Queryable()
           .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
           .Include(x => x.CreationStaff)
           .Include(x => x.CreationStaff.Department)
           .Include(x => x.Receiver)
           .Include(x => x.Assigner)
           .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
        if (!(repairRequest.Delete == false && (repairRequest.Status == RepairRequestStatus.Status3 || repairRequest.Status == RepairRequestStatus.Status2 || repairRequest.Status == RepairRequestStatus.Status14 || repairRequest.Status == RepairRequestStatus.Status5 || repairRequest.Status == RepairRequestStatus.Status11 || repairRequest.Status == RepairRequestStatus.Status13)))
            throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể khảo sát tiếp!");
        repairRequest.SurveyDate = DateTime.Now;
        repairRequest.Status = RepairRequestStatus.Status4;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;
        var staff = await _staffRepository.QueryableAsNoTracking()
            .FirstOrDefaultAsync(x => !x.Delete && x.UserId == _currentUserId);
        if (staff == null) throw new Exception("Nhân viên không tồn tại trong hệ thống.");

        bool unapproved = repairRequest.Status == RepairRequestStatus.Status14;

        // Lần khảo sát đầu tiên (Survey0)

        if (repairRequest.SurveyDate == null || repairRequest.Review == null
            || (unapproved && repairRequest.SurveyDate != null && repairRequest.Review != null))
        {
            repairRequest.SurveyContent = model.SurveyContent;
            repairRequest.SurveyDate = DateTime.Now;
            repairRequest.Review = model.Review;
            repairRequest.SurveyEngineerId = staff.Id;
        }
        //  lần 1
        else if (repairRequest.Survey1Date == null || repairRequest.Review1 == null
            || (unapproved && repairRequest.Survey1Date != null && repairRequest.Review1 != null))
        {
            repairRequest.Survey1Content = model.SurveyContent;
            repairRequest.Survey1Date = DateTime.Now;
            repairRequest.Review1 = model.Review;
            repairRequest.Survey1EngineerId = staff.Id;
        }
        // lần 2
        else if (repairRequest.Survey2Date == null || repairRequest.Review2 == null
            || (unapproved && repairRequest.Survey2Date != null && repairRequest.Review2 != null))
        {
            repairRequest.Survey2Content = model.SurveyContent;
            repairRequest.Survey2Date = DateTime.Now;
            repairRequest.Review2 = model.Review;
            repairRequest.Survey2EngineerId = staff.Id;
        }
        else
        {
            throw new InvalidOperationException("Phiếu đã được khảo sát đủ số lần cho phép.");
        }

        await _repository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairRequestViewModel>(repairRequest);
    }

    //public async Task<RepairRequestViewModel> ApproveReview(Guid id, ApproveReviewRepairRequestViewModel model)
    //{
    //    var repairRequest = await _repository.Queryable()
    //      .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
    //      .Include(x => x.CreationStaff)
    //      .Include(x => x.CreationStaff.Department)
    //      .Include(x => x.Receiver)
    //      .Include(x => x.Assigner)
    //      .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
    //    if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
    //    if (repairRequest is not { Delete: false, Status: RepairRequestStatus.Status4 })
    //        throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể duyệt tiếp!");

    //    bool unapproved = repairRequest.Status == RepairRequestStatus.Status14;

    //    if (repairRequest.ReviewApproverId == null && repairRequest.ReviewApprovalDate == null
    //        || unapproved && repairRequest.ReviewApproverId != null && repairRequest.ReviewApprovalDate != null)
    //    {
    //        repairRequest.ReviewApproverId = model.ReviewApproverId;
    //        repairRequest.ReviewApprovalDate = model.ReviewApprovalDate;
    //    }
    //    else if (repairRequest.Review1ApproverId == null && repairRequest.Review1ApprovalDate == null
    //        || unapproved && repairRequest.Review1ApproverId != null && repairRequest.Review1ApprovalDate != null)
    //    {
    //        repairRequest.Review1ApproverId = model.ReviewApproverId;
    //        repairRequest.Review1ApprovalDate = model.ReviewApprovalDate;
    //    }
    //    else if (repairRequest.Review2ApproverId == null && repairRequest.Review2ApprovalDate == null
    //        || unapproved && repairRequest.Review2ApproverId != null && repairRequest.Review2ApprovalDate != null)
    //    {
    //        repairRequest.Review2ApproverId = model.ReviewApproverId;
    //        repairRequest.Review2ApprovalDate = model.ReviewApprovalDate;
    //    }
    //    else
    //    {
    //        throw new InvalidOperationException("Phiếu này đã được duyệt đủ số lần cho phép.");
    //    }

    //    repairRequest.Status = model.IsApproved ? RepairRequestStatus.Status13 : RepairRequestStatus.Status14;
    //    repairRequest.UpdateDate = DateTime.Now;
    //    repairRequest.UpdatorId = _currentUserId;

    //    await _repository.UpdateAsync(repairRequest);
    //    await _repository.SaveNowAsync();
    //    return _mapper.Map<RepairRequestViewModel>(repairRequest);
    //}
    //public async Task<RepairRequestViewModel> Survey(Guid id, SurveyRepairRequestViewModel model)
    //{
    //    var repairRequest = await _repository.Queryable()
    //       .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
    //       .Include(x => x.CreationStaff)
    //       .Include(x => x.CreationStaff.Department)
    //       .Include(x => x.Receiver)
    //       .Include(x => x.Assigner)
    //       .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
    //    if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
    //    if (!(repairRequest.Delete == false && (repairRequest.Status == RepairRequestStatus.Status3 || repairRequest.Status == RepairRequestStatus.Status2 || repairRequest.Status == RepairRequestStatus.Status14 || repairRequest.Status == RepairRequestStatus.Status5 || repairRequest.Status == RepairRequestStatus.Status11 || repairRequest.Status == RepairRequestStatus.Status13)))
    //        throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể khảo sát tiếp!");
    //    repairRequest.SurveyDate = DateTime.Now;
    //    repairRequest.Status = RepairRequestStatus.Status4;
    //    repairRequest.UpdateDate = DateTime.Now;
    //    repairRequest.UpdatorId = _currentUserId;
    //    var staff = await _staffRepository.QueryableAsNoTracking()
    //        .FirstOrDefaultAsync(x => !x.Delete && x.UserId == _currentUserId);
    //    if (staff == null) throw new Exception("Nhân viên không tồn tại trong hệ thống.");

    //    bool unapproved = repairRequest.Status == RepairRequestStatus.Status14;

    //    // Lần khảo sát đầu tiên (Survey0)

    //    if (repairRequest.SurveyDate == null || repairRequest.Review == null
    //        || (unapproved && repairRequest.SurveyDate != null && repairRequest.Review != null))
    //    {
    //        repairRequest.SurveyContent = model.SurveyContent;
    //        repairRequest.SurveyDate = DateTime.Now;
    //        repairRequest.Review = model.Review;
    //        repairRequest.SurveyEngineerId = staff.Id;
    //    }
    //    //  lần 1
    //    else if (repairRequest.Survey1Date == null || repairRequest.Review1 == null
    //        || (unapproved && repairRequest.Survey1Date != null && repairRequest.Review1 != null))
    //    {
    //        repairRequest.Survey1Content = model.SurveyContent;
    //        repairRequest.Survey1Date = DateTime.Now;
    //        repairRequest.Review1 = model.Review;
    //        repairRequest.Survey1EngineerId = staff.Id;
    //    }
    //    // lần 2
    //    else if (repairRequest.Survey2Date == null || repairRequest.Review2 == null
    //        || (unapproved && repairRequest.Survey2Date != null && repairRequest.Review2 != null))
    //    {
    //        repairRequest.Survey2Content = model.SurveyContent;
    //        repairRequest.Survey2Date = DateTime.Now;
    //        repairRequest.Review2 = model.Review;
    //        repairRequest.Survey2EngineerId = staff.Id;
    //    }
    //    else
    //    {
    //        throw new InvalidOperationException("Phiếu đã được khảo sát đủ số lần cho phép.");
    //    }

    //    await _repository.UpdateAsync(repairRequest);
    //    await _repository.SaveNowAsync();
    //    return _mapper.Map<RepairRequestViewModel>(repairRequest);
    //}

    public async Task<RepairRequestViewModel> ApproveReview(Guid id, ApproveReviewRepairRequestViewModel model)
    {
        var repairRequest = await _repository.Queryable()
          .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
          .Include(x => x.CreationStaff)
          .Include(x => x.CreationStaff.Department)
          .Include(x => x.Receiver)
          .Include(x => x.Assigner)
          .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
        if (repairRequest is not { Delete: false, Status: RepairRequestStatus.Status4 })
            throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể duyệt tiếp!");

        bool unapproved = repairRequest.Status == RepairRequestStatus.Status14;

        if (repairRequest.ReviewApproverId == null && repairRequest.ReviewApprovalDate == null
            || unapproved && repairRequest.ReviewApproverId != null && repairRequest.ReviewApprovalDate != null)
        {
            repairRequest.ReviewApproverId = model.ReviewApproverId;
            repairRequest.ReviewApprovalDate = DateTime.Now;
        }
        else if (repairRequest.Review1ApproverId == null && repairRequest.Review1ApprovalDate == null
            || unapproved && repairRequest.Review1ApproverId != null && repairRequest.Review1ApprovalDate != null)
        {
            repairRequest.Review1ApproverId = model.ReviewApproverId;
            repairRequest.Review1ApprovalDate = DateTime.Now;
        }
        else if (repairRequest.Review2ApproverId == null && repairRequest.Review2ApprovalDate == null
            || unapproved && repairRequest.Review2ApproverId != null && repairRequest.Review2ApprovalDate != null)
        {
            repairRequest.Review2ApproverId = model.ReviewApproverId;
            repairRequest.Review2ApprovalDate = DateTime.Now;
        }
        else
        {
            throw new InvalidOperationException("Phiếu này đã được duyệt đủ số lần cho phép.");
        }
        repairRequest.ReviewApprovalDate = DateTime.Now;
        repairRequest.Status = model.IsApproved ? RepairRequestStatus.Status13 : RepairRequestStatus.Status14;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairRequestViewModel>(repairRequest);
    }
    public async Task<RepairRequestViewModel> AppointExternalUnit(Guid id, DateTime date)
    {
        var repairRequest = await _repository.Queryable()
          .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(y => y.UploadFile)
          .Include(x => x.CreationStaff)
          .Include(x => x.CreationStaff.Department)
          .Include(x => x.Receiver)
          .Include(x => x.Assigner)
          .Include(x => x.SurveyEngineer).FirstOrDefaultAsync(x => x.Id == id && !x.Delete);
        if (repairRequest == null) throw new Exception("Yêu cầu sửa chữa không tồn tại trong hệ thống.");
        //if (repairRequest is not { Delete: false, Status: RepairRequestStatus.Status10 })
        //    throw new Exception("Trạng thái báo hỏng: " + repairRequest.Status.GetDescription() + ". Không thể chuyển bên ngoài tiếp!");

        repairRequest.ExternalUnitAppointmentDate = date;
        repairRequest.Review = RepairRequestReview.Review3;
        repairRequest.Status = RepairRequestStatus.Status5;
        repairRequest.UpdateDate = DateTime.Now;
        repairRequest.UpdatorId = _currentUserId;

        await _repository.UpdateAsync(repairRequest);
        await _repository.SaveNowAsync();
        return _mapper.Map<RepairRequestViewModel>(repairRequest);
    }
}