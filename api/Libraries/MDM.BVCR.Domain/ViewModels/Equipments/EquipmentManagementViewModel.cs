namespace MDM.BVCR.Domain.ViewModels.Equipments
{
    public class EquipmentManagementViewModel : ViewModelEntityUser
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Thiết bị
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// Id tổ quản lí
        /// </summary>
        public Guid? GroupId { get; set; }

        /// <summary>
        /// Tổ quản lí
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Id nhân viên quản lí
        /// </summary>
        public Guid? ManagementId { get; set; }

        /// <summary>
        /// Nhân viên quản lí
        /// </summary>
        public string ManagementName { get; set; }

        /// <summary>
        /// Id khoa phụ trách sử dụng
        /// </summary>
        public Guid? DepartmentId { get; set; }

        /// <summary>
        /// Khoa phụ trách sử dụng
        /// </summary>
        public string DepartmentName { get; set; }

        /// <summary>
        /// Id người phụ trách sử dụng
        /// </summary>
        public Guid? UsingStaffId { get; set; }

        /// <summary>
        /// Người phụ trách sử dụng
        /// </summary>
        public string UsingStaffName { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public Guid? StorageId { get; set; }

        /// <summary>
        /// Tên kho
        /// </summary>
        public string StorageName { get; set; }

        public bool IsUsing { get; set; }
    }
}
