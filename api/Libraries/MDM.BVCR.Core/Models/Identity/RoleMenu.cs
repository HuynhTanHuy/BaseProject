using MDM.BVCR.Core.Models.Menus;

namespace MDM.BVCR.Core.Models.Identity
{
    public class RoleMenu : AuditedEntity
    {
        public Guid MenuId { get; set; }
        public Guid RoleId { get; set; }
        public virtual Menu Menu { get; set; }
        public virtual AspNetRole Role { get; set; }
    }
}
