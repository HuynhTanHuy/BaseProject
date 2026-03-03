using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Equipments
{
    /// <summary>
    /// Loại vật tư tiêu hao
    /// </summary>
    public class ConsumableMaterialGroup : AuditedEntity, IIsUsing
    {
        /// <summary>
        /// Mã
        /// </summary>
        [Required]
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        [Required]
        [StringLength(500, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        public bool IsUsing { get; set; }
        [StringLength(50, MinimumLength = 0)]
        public string Unit { get; set; }

    }
}
