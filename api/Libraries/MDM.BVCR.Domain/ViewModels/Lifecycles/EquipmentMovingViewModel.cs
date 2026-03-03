namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    public class EquipmentMovingViewModel : ViewModelEntityUser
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
        /// Thời gian hẹn chuyển ra
        /// </summary>
        public DateTime? AppointmentToMoveOutDate { get; set; }

        /// <summary>
        /// Thời gian chuyển ra
        /// </summary>
        public DateTime? MovingOutDate { get; set; }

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
        public string DeliveredEngineerName { get; set; }

        /// <summary>
        /// Id khoa giao
        /// </summary>
        public Guid? DeliveredDepartmentId { get; set; }

        /// <summary>
        /// Khoa giao
        /// </summary>
        public string DeliveredDepartmentName { get; set; }

        /// <summary>
        /// Id kỹ sư nhận
        /// </summary>
        public Guid? ReceivedEngineerId { get; set; }

        /// <summary>
        /// Kỹ sư nhận
        /// </summary>
        public string ReceivedEngineerName { get; set; }

        /// <summary>
        /// Id khoa nhận
        /// </summary>
        public Guid? ReceivedDepartmentId { get; set; }

        /// <summary>
        /// Khoa nhận
        /// </summary>
        public string ReceivedDepartmentName { get; set; }

        /// <summary>
        /// Nhân viên đơn vị giao
        /// </summary>
        public string DeliveredUnitStaff { get; set; }

        /// <summary>
        /// Nhân viên đơn vị nhận
        /// </summary>
        public string ReceivedUnitStaff { get; set; }
    }
}
