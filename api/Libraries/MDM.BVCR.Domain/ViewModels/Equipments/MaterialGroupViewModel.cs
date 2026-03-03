using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    /// <summary>
    /// Nhóm vật tư không tiêu hao
    /// </summary>
    public class MaterialGroupViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Đã sử dụng
        /// </summary>
        public bool IsUsing { get; set; }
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
        public decimal DepreciationRate { get; set; }
    }
}
