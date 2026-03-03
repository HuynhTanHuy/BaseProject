using System.Security.Claims;
using MDM.BVCR.Core;
using Quartz.Util;

namespace MDM.BVCR.AuthorizeProviders;

public class UserResolveService(IHttpContextAccessor httpContextAccessor) : IUserResolveService
{
    public Guid GetCurrentSessionUserId()
    {
        var currentSessionUserId = httpContextAccessor.HttpContext?.User.FindFirstValue("Id");
        return !currentSessionUserId.IsNullOrWhiteSpace() ? new Guid(currentSessionUserId) : Guid.Empty;
    }
}