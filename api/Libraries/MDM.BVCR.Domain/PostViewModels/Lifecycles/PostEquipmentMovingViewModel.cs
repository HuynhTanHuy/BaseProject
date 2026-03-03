namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    public class PostEquipmentMovingViewModel
    {
        /// <summary>
        /// Phiếu yêu cầu sửa chữa
        /// </summary>
        public Guid RepairRequestId { get; set; }

        /// <summary>
        /// Id đơn vị sửa chữa
        /// </summary>
        public Guid? RepairUnitId { get; set; }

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
        /// Id kỹ sư giao
        /// </summary>
        public Guid? DeliveredEngineerId { get; set; }

        /// <summary>
        /// Nhân viên đơn vị nhận
        /// </summary>
        public string ReceivedUnitStaff { get; set; }
    }

    public class ReceiveEquipmentViewModel
    {
        /// <summary>
        /// Thời gian chuyển vào
        /// </summary>
        public DateTime MovingInDate { get; set; }

        /// <summary>
        /// Id kỹ sư nhận
        /// </summary>
        public Guid? ReceivedEngineerId { get; set; }

        /// <summary>
        /// Nhân viên đơn vị giao
        /// </summary>
        public string DeliveredUnitStaff { get; set; }
    }

    public class DepartmentConfirmEquipmentMovingViewModel
    {
        public Guid DepartmentId { get; set; }
        public bool MovingOut { get; set; }
    }
}
