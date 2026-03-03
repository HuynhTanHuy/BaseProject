namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostMaterialManagementViewModel
    {
        /// <summary>
        /// Id vật tư không tiêu hao
        /// </summary>
        public Guid MaterialId { get; set; }

        /// <summary>
        /// Id tổ quản lí
        /// </summary>
        public Guid GroupId { get; set; }

        /// <summary>
        /// Id nhân viên quản lí
        /// </summary>
        public Guid ManagementId { get; set; }

        /// <summary>
        /// Id khoa phụ trách sử dụng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Id người phụ trách sử dụng
        /// </summary>
        public Guid UsingStaffId { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public Guid StorageId { get; set; }
    }
}
