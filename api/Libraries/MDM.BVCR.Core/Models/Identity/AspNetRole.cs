using MDM.BVCR.Utility;
using Microsoft.AspNetCore.Identity;

namespace MDM.BVCR.Core.Models.Identity;

public class AspNetRole : IdentityRole<Guid>
{
    public bool IsDefault { get; set; }
    public virtual ICollection<RoleMenu> Menus { get; set; }
    public AspNetRole()
    {
        Id = GuidComb.GenerateComb();
        Menus = [];
    }
}