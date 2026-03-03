using MDM.BVCR.Core.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Equipments
{
    /// <summary>
    /// Loại thiết bị
    /// </summary>
    public class EquipmentType : AuditedEntity, IIsUsing
    {
        /// <summary>
        /// Mã loại thiết bị
        /// </summary>
        [Required]
        [StringLength(1, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên loại thiết bị
        /// </summary>
        [Required]
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
