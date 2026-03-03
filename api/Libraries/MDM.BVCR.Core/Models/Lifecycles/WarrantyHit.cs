using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    /// <summary>
    /// Lượt bảo hành
    /// </summary>
    public class WarrantyHit : AuditedEntity
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Thiết bị
        /// </summary>
        public virtual Equipment Equipment { get; set; }

        /// <summary>
        /// Id Đơn vị bảo hành
        /// </summary>
        public Guid WarrantyUnitId { get; set; }

        /// <summary>
        /// Đơn vị bảo hành
        /// </summary>
        public virtual WarrantyUnit WarrantyUnit { get; set; }

        /// <summary>
        /// Tiến độ thực hiện
        /// </summary>
        public ImplementationProgress Progress { get; set; }

        /// <summary>
        /// Id Kỹ sư giám sát
        /// </summary>
        public Guid? SupervisingEngineerId { get; set; }

        /// <summary>
        /// Kỹ sư giám sát
        /// </summary>
        public virtual Staff SupervisingEngineer { get; set; }

        /// <summary>
        /// Id nhân viên khoa xác nhận
        /// </summary>
        public Guid? DepartmentStaffId { get; set; }

        /// <summary>
        /// Nhân viên khoa xác nhận
        /// </summary>
        public virtual Staff DepartmentStaff { get; set; }

        /// <summary>
        /// Đánh giá chất lượng
        /// </summary>
        public Quality Quality { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Ngày bắt đầu thực hiện
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Ngày hoàn thành
        /// </summary>
        public DateTime? CompleteDate { get; set; }

        /// <summary>
        /// Ngày kỹ sư xác nhận
        /// </summary>
        public DateTime? EngineerConfirmationDate { get; set; }

        /// <summary>
        /// Ngày khoa xác nhận
        /// </summary>
        public DateTime? DepartmentConfirmationDate { get; set; }
    }
}
