using MDM.BVCR.Core.Models.Hospitals;
using System.Text.Json.Serialization;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Khoa kiểm kê
    /// </summary>
    public class InventoryDepartment : AuditedEntity
    {
        /// <summary>
        /// Id lịch kiểm kê
        /// </summary>
        public Guid InventoryScheduleId { get; set; }

        /// <summary>
        /// Lịch kiểm kê
        /// </summary>
        [JsonIgnore] 
        public virtual InventorySchedule InventorySchedule { get; set; }

        /// <summary>
        /// Thời gian thực hiện
        /// </summary>
        public DateTime ExcuteDate { get; set; }

        /// <summary>
        /// Thời gian hoàn thành
        /// </summary>
        public DateTime? CompleteDate { get; set; }

        /// <summary>
        /// Thời gian khoa xác nhận
        /// </summary>
        public DateTime? DepartmentApproveDate { get; set; }

        /// <summary>
        /// Id Khoa phòng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Khoa phòng
        /// </summary>
        public virtual Department Department { get; set; }

        /// <summary>
        /// Id Nhân viên khoa xác nhận
        /// </summary>
        public Guid? StaffId { get; set; }

        /// <summary>
        /// Nhân viên khoa xác nhận
        /// </summary>
        public virtual Staff Staff { get; set; }

        /// <summary>
        /// Danh sách thiết bị kiểm kê
        /// </summary>
        public virtual ICollection<InventoryEquipment> Equipments { get; set; }

        /// <summary>
        /// Danh sách nhân viên kiểm kê
        /// </summary>
        public virtual ICollection<InventoryScheduleStaff> Staffs { get; set; }
    }
}
