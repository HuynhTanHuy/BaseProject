using MDM.BVCR.Domain.ViewModels.Menus;

namespace MDM.BVCR.Domain.ViewModels.Identity
{
    public class RoleViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsDefault { get; set; }
        public List<MenuViewModel> Menus { get; set; }
    }
    public class RolesViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsDefault { get; set; }
    }
}
