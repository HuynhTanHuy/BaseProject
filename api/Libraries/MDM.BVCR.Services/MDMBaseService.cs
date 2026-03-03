using AutoMapper;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Domain.ViewModels.Identity;
using Microsoft.AspNetCore.Http;
using Quartz.Util;
using System.Security.Claims;

namespace MDM.BVCR.Services;

public class MDMBaseService : IMDMBaseService
{
    public readonly IHttpContextAccessor _httpContextAccessor;
    public readonly IRepository<ApplicationUser> _userRepository;
    public readonly IMapper _mapper;
    //public readonly ICacheService cacheService;

    public MDMBaseService(
        IHttpContextAccessor httpContextAccessor,
        IRepository<ApplicationUser> userRepository,
        IMapper mapper)
    {
        _httpContextAccessor = httpContextAccessor;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public MDMBaseService() { }

    public ApplicationUserViewModel GetCurrentApplicationUser()
    {
        var userId = GetCurrentUserId();
        var user = _userRepository.Find(userId);
        return _mapper.Map<ApplicationUser, ApplicationUserViewModel>(user);
    }

    public Guid GetCurrentUserId()
    {
        var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue("Id");
        return !userId.IsNullOrWhiteSpace() ? new Guid(userId) : Guid.Empty;
    }

    public IList<string> GetRolesOfCurrentUser()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null || httpContext.User == null)
        {
            throw new Exception("HttpContext hoặc User không tồn tại.");
        }

        var listRoles = httpContext.User.FindAll(ClaimTypes.Role)?.Select(x => x.Value).ToList();
        return listRoles ?? new List<string>();
    }
}