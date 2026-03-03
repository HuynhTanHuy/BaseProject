using MDM.BVCR.Core.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Phân loại thanh lý
    /// </summary>
    public class LiquidationType : AuditedEntity, IIsUsing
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
        /// Giá trị từ
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal FromValue { get; set; }

        /// <summary>
        /// Giá trị đến
        /// </summary>
        [Column(TypeName = "decimal(11,0)")]
        public decimal ToValue { get; set; }

        /// <summary>
        /// ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
