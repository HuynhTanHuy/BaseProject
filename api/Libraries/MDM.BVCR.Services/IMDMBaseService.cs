using MDM.BVCR.Domain.ViewModels.Identity;

namespace MDM.BVCR.Services
{
    public interface IMDMBaseService
    {
        Guid GetCurrentUserId();
        ApplicationUserViewModel GetCurrentApplicationUser();
        IList<string> GetRolesOfCurrentUser();
    }
}
