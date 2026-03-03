using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    /// <summary>
    /// Nhóm vật tư tiêu hao
    /// </summary>
    public class ConsumableMaterialGroupViewModel : ViewModelEntity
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
    }
}
