using MDM.BVCR.Core.Models.Equipments;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Thiết bị thanh lý
    /// </summary>
    public class LiquidationEquipment : Entity
    {
        /// <summary>
        /// Id thanh lý
        /// </summary>
        public Guid LiquidationId { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Thiết bị
        /// </summary>
        public virtual Equipment Equipment { get; set; }


        /// <summary>
        /// Thanh lý
        /// </summary>
        public virtual Liquidation Liquidation { get; set; }

        /// <summary>
        /// Giá báo giá
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal QuotePrice { get; set; }

        /// <summary>
        /// Giá được chọn
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal SelectedPrice { get; set; }

        /// <summary>
        /// Đã được bàn giao
        /// </summary>
        public bool IsHandedOver { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
