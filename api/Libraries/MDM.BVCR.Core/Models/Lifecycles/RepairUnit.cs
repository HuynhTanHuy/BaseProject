using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Suppliers;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    public class RepairUnit : AuditedEntityUser, IIsUsing
    {
        /// <summary>
        /// Id đơn vị bảo hành trước
        /// </summary>
        public Guid? PreviousUnitId { get; set; }

        /// <summary>
        /// Đơn vị bảo hành trước
        /// </summary>
        public virtual RepairUnit PreviousUnit { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Thiết bị
        /// </summary>
        public virtual Equipment Equipment { get; set; }

        /// <summary>
        /// Id đối tác
        /// </summary>
        public Guid CurrentUnitId { get; set; }

        /// <summary>
        /// Đối tác
        /// </summary>
        public virtual Supplier CurrentUnit { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Ngày kí
        /// </summary>
        public DateTime? SigningDate { get; set; }

        /// <summary>
        /// Số hợp đồng
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Từ ngày
        /// </summary>
        public DateTime From { get; set; }

        /// <summary>
        /// Đến ngày
        /// </summary>
        public DateTime To { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế
        /// </summary>
        public bool IsIncludeReplacementParts { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế từ ngày
        /// </summary>
        public DateTime? IncludeReplacementPartsFrom { get; set; }

        /// <summary>
        /// Bao gồm linh kiện thay thế đến ngày
        /// </summary>
        public DateTime? IncludeReplacementPartsTo { get; set; }

        /// <summary>
        /// Hiệu lực
        /// </summary>
        public bool IsValidity { get; set; }

        public bool IsUsing { get; set; }
        
        /// <summary>
        /// Đã gửi cảnh báo mức độ thấp
        /// </summary>
        public bool IsSentLowLevelWarning { get; set; }
        
        /// <summary>
        /// Đã gửi cảnh báo mức độ trung bình
        /// </summary>
        public bool IsSentMediumLevelWarning { get; set; }
        
        /// <summary>
        /// Số lần gửi cảnh báo mức độ khẩn cấp
        /// </summary>
        public int SentEmergencyLevelCount { get; set; }
    }
}
