using MDM.BVCR.Core.Models.Hospitals;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    /// <summary>
    /// Điều chuyển thiết bị
    /// </summary>
    public class EquipmentMoving : AuditedEntityUser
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
        /// Phiếu yêu cầu sửa chữa
        /// </summary>
        public Guid RepairRequestId { get; set; }
        
        /// <summary>
        /// Id đơn vị sửa chữa
        /// </summary>
        public Guid RepairUnitId { get; set; }
        
        /// <summary>
        /// Đơn vị sửa chữa
        /// </summary>
        public virtual RepairUnit RepairUnit { get; set; }
        
        /// <summary>
        /// Thời gian hẹn chuyển ra
        /// </summary>
        public DateTime AppointmentToMoveOutDate { get; set; }

        /// <summary>
        /// Thời gian chuyển ra
        /// </summary>
        public DateTime MovingOutDate { get; set; }

        /// <summary>
        /// Thời gian hẹn chuyển vào
        /// </summary>
        public DateTime? AppointmentToMoveInDate { get; set; }

        /// <summary>
        /// Thời gian chuyển vào
        /// </summary>
        public DateTime? MovingInDate { get; set; }

        /// <summary>
        /// Id kỹ sư giao
        /// </summary>
        public Guid DeliveredEngineerId { get; set; }

        /// <summary>
        /// Kỹ sư giao
        /// </summary>
        public virtual Staff DeliveredEngineer { get; set; }

        /// <summary>
        /// Id khoa giao
        /// </summary>
        public Guid? DeliveredDepartmentId { get; set; }

        /// <summary>
        /// Khoa giao
        /// </summary>
        public virtual Department DeliveredDepartment { get; set; }

        /// <summary>
        /// Id kỹ sư nhận
        /// </summary>
        public Guid? ReceivedEngineerId { get; set; }

        /// <summary>
        /// Kỹ sư nhận
        /// </summary>
        public virtual Staff ReceivedEngineer { get; set; }

        /// <summary>
        /// Id khoa nhận
        /// </summary>
        public Guid? ReceivedDepartmentId { get; set; }

        /// <summary>
        /// Khoa nhận
        /// </summary>
        public virtual Department ReceivedDepartment { get; set; }

        /// <summary>
        /// Nhân viên đơn vị giao
        /// </summary>
        public string DeliveredUnitStaff { get; set; }

        /// <summary>
        /// Nhân viên đơn vị nhận
        /// </summary>
        public string ReceivedUnitStaff { get; set; }
        
        /// <summary>
        /// Đã thông báo đến hẹn chuyển ra
        /// </summary>
        public bool IsRemindMovingOut { get; set; }
        
        /// <summary>
        /// Đã thông báo đến hẹn chuyển vào
        /// </summary>
        public bool IsRemindMovingIn { get; set; }
    }
}
