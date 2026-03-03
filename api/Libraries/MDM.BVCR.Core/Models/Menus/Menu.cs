using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Menus
{
    public class Menu : AuditedEntity
    {
        /// <summary>
        /// Tên
        /// </summary>
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        /// <summary>
        /// Icon
        /// </summary>
        [StringLength(200, MinimumLength = 0)]
        public string Icon { get; set; }

        /// <summary>
        /// Đường dẫn (Mã đối với bản mobile)
        /// </summary>
        [StringLength(200, MinimumLength = 0)]
        public string Route { get; set; }

        /// <summary>
        /// Id menu cấp cha
        /// </summary>
        public Guid? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public virtual Menu Parent { get; set; }

        /// <summary>
        /// Thứ tự
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Phân biệt menu web và mobile (true = web, false = mobile)
        /// </summary>
        public bool IsWeb { get; set; }

        /// <summary>
        /// Danh sách menu con
        /// </summary>
        public virtual ICollection<Menu> Children { get; set; }

        /// <summary>
        /// Danh sách role menu
        /// </summary>
        public virtual ICollection<RoleMenu> Roles { get; set; }
        
        public Menu()
        {
            Children = [];
            Order = 0;
            Roles = [];
        }
    }
}
