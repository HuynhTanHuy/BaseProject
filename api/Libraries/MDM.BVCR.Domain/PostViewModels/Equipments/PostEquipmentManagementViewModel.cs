namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostEquipmentManagementViewModel
    { 
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid? EquipmentId { get; set; }

        /// <summary>
        /// Id tổ quản lí
        /// </summary>
        public Guid? GroupId { get; set; }

        /// <summary>
        /// Id nhân viên quản lí
        /// </summary>
        public Guid? ManagementId { get; set; }

        /// <summary>
        /// Id khoa phụ trách sử dụng
        /// </summary>
        public Guid? DepartmentId { get; set; }

        /// <summary>
        /// Id người phụ trách sử dụng
        /// </summary>
        public Guid? UsingStaffId { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public Guid? StorageId { get; set; }
    }
}
