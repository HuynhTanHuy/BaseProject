using MDM.BVCR.Utility.Enums.Lifecycles;
using System.Text.Json.Serialization;

namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    /// <summary>
    /// Lượt bảo trì
    /// </summary>
    public class PostMaintenanceHitViewModel
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Id Đơn vị bảo trì
        /// </summary>
        public Guid? MaintenanceUnitId { get; set; }

        /// <summary>
        /// Id Kỹ sư giám sát/thực hiện
        /// </summary>
        public Guid? SupervisingEngineerId { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Ngày bắt đầu thực hiện
        /// </summary>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// Ngày hoàn thành
        /// </summary>
        public DateTime? CompleteDate { get; set; }

        /// <summary>
        /// Ngày kỹ sư xác nhận
        /// </summary>
        public DateTime? EngineerConfirmationDate { get; set; }
        /// <summary>
        /// Id nhân viên khoa xác nhận
        /// </summary>
        public Guid? DepartmentStaffId { get; set; }

        /// <summary>
        /// Ngày khoa xác nhận
        /// </summary>
        public DateTime? DepartmentConfirmationDate { get; set; }

        /// <summary>
        /// Đánh giá chất lượng
        /// </summary>

        [JsonConverter(typeof(JsonStringEnumConverter))]

        public Quality? Quality { get; set; }
        /// <summary>
        /// Tiến độ thực hiện
        /// </summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]

        public ImplementationProgress? Progress { get; set; }

        /// <summary>
        /// Danh sách kiểm tra
        /// </summary>
        public List<PostMaintenanceHitChecklistViewModel> Checklists { get; set; }

    }

    public class CompleteMaintenanceHitViewModel
    {
        /// <summary>
        /// Ngày hoàn thành
        /// </summary>
        public DateTime? CompleteDate { get; set; }

        /// <summary>
        /// Ngày kỹ sư xác nhận
        /// </summary>
        public DateTime? EngineerConfirmationDate { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }

    public class DepartmentConfirmMaintenanceHitViewModel
    {
        /// <summary>
        /// Id nhân viên khoa xác nhận
        /// </summary>
        public Guid? DepartmentStaffId { get; set; }

        /// <summary>
        /// Ngày khoa xác nhận
        /// </summary>
        public DateTime? DepartmentConfirmationDate { get; set; }

        /// <summary>
        /// Đánh giá chất lượng
        /// </summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Quality? Quality { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
