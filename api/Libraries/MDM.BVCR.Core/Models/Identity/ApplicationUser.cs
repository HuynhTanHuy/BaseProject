using Microsoft.AspNetCore.Identity;

namespace MDM.BVCR.Core.Models.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public int LoginCount { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public DateTime? LastLogoutTime { get; set; }
    }
}
