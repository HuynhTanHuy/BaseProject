using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    /// <summary>
    /// Lượt kiểm định
    /// </summary>
    public class InspectionHit : AuditedEntityUser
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
        public Guid? InspectionUnitId { get; set; }

        /// <summary>
        /// Đơn vị bảo hành
        /// </summary>
        public virtual InspectionUnit InspectionUnit { get; set; }

        /// <summary>
        /// Tiến độ thực hiện
        /// </summary>
        public ImplementationProgress Progress { get; set; }

        /// <summary>
        /// Id Kỹ sư giám sát/thực hiện
        /// </summary>
        public Guid? SupervisingEngineerId { get; set; }

        /// <summary>
        /// Kỹ sư giám sát/thực hiện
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

        /// <summary>
        /// Id phiếu yêu cầu sữa chữa
        /// </summary>
        public Guid? RepairRequestId { get; set; }

        /// <summary>
        /// Phiếu yêu cầu sữa chữa
        /// </summary>
        public virtual RepairRequest RepairRequest { get; set; }
    }
}
