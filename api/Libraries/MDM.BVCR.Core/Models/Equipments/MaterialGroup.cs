using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Equipments
{
    /// <summary>
    /// Nhóm vật tư không tiêu hao
    /// </summary>
    public class MaterialGroup : AuditedEntity, IIsUsing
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

        /// <summary>
        /// Số năm khấu hao
        /// </summary>
        public int DepreciationYears { get; set; }

        /// <summary>
        /// Số lần khấu hao/năm
        /// </summary>
        public int DepreciationTimePerYear { get; set; }

        /// <summary>
        /// Tổng số lần khấu hao
        /// </summary>
        public int TotalDepreciationTimes { get; set; }

        /// <summary>
        /// Tỉ lệ khấu hao
        /// </summary>
        [Column(TypeName = "decimal(4,2)")]
        public decimal DepreciationRate { get; set; }

    }
}
