using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostEquipmentGroupViewModel
    {
        /// <summary>
        /// Mã nhóm thiết bị
        /// </summary>
        [Required]
        [StringLength(3, MinimumLength = 0)]
        public string Code { get; set; }
        public string CodeTSCD { get; set; }

        /// <summary>
        /// Tên nhóm thiết bị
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
        [Column(TypeName = "decimal(5,2)")]
        public decimal DepreciationRate { get; set; }
    }
}
