using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Menus
{
    public class PostMenuViewModel
    {
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        [StringLength(200, MinimumLength = 0)]
        public string Icon { get; set; }

        [StringLength(200, MinimumLength = 0)]
        public string Route { get; set; }

        public int Order { get; set; }

        public Guid? ParentId { get; set; }

        public bool IsWeb { get; set; }
    }

    public class PostMenuRoleViewModel
    {
        public Guid MenuId { get; set; }
    }
}
