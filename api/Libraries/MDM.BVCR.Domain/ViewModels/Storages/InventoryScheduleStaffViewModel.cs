namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class InventoryScheduleStaffViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id nhân viên kiểm kê
        /// </summary>
        public Guid StaffId { get; set; }

        /// <summary>
        /// Nhân viên kiểm kê
        /// </summary>
        public string StaffName { get; set; }

        /// <summary>
        /// Id lịch kiểm kê
        /// </summary>
        public Guid InventoryDepartmentId { get; set; }
    }
}
