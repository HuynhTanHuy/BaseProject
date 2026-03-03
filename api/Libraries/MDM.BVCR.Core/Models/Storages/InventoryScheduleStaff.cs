using MDM.BVCR.Core.Models.Hospitals;

namespace MDM.BVCR.Core.Models.Storages
{
    public class InventoryScheduleStaff : Entity
    {
        /// <summary>
        /// Id khoa kiểm kê
        /// </summary>
        public Guid InventoryDepartmentId { get; set; }

        /// <summary>
        /// Id nhân viên kiểm kê
        /// </summary>
        public Guid StaffId { get; set; }

        /// <summary>
        /// Nhân viên kiểm kê
        /// </summary>
        public virtual Staff Staff { get; set; }
    }
}
