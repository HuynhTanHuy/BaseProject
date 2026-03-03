using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    public class PostRepairHitViewModel
    {
        public Guid RepairRequestId { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Id Đơn vị thực hiện
        /// </summary>
        public Guid? RepairUnitId { get; set; }

        /// <summary>
        /// Id Kỹ sư giám sát/ thực hiện
        /// </summary>
        public Guid? SupervisingEngineerId { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Ngày bắt đầu thực hiện
        /// </summary>
        public DateTime StartDate { get; set; }
    }

    public class CompleteRepairHitViewModel
    {
        /// <summary>
        /// Ngày hoàn thành
        /// </summary>
        public DateTime CompleteDate { get; set; }

        /// <summary>
        /// Ngày kỹ sư xác nhận
        /// </summary>
        public DateTime EngineerConfirmationDate { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }

    public class DepartmentConfirmRepairHitViewModel
    {
        /// <summary>
        /// Id nhân viên khoa xác nhận
        /// </summary>
        public Guid DepartmentStaffId { get; set; }

        /// <summary>
        /// Ngày khoa xác nhận
        /// </summary>
        public DateTime DepartmentConfirmationDate { get; set; }

        /// <summary>
        /// Đánh giá chất lượng
        /// </summary>
        public Quality Quality { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
