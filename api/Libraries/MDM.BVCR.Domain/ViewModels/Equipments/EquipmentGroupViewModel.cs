using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class EquipmentGroupViewModel : ViewModelEntity
    {
        /// <summary>
        /// Mã nhóm thiết bị
        /// </summary>
        public string Code { get; set; }
        public string CodeTSCD { get; set; }

        /// <summary>
        /// Tên nhóm thiết bị
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
        public string Unit { get; set; }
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
