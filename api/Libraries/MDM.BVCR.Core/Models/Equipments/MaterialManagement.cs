using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Storages;

namespace MDM.BVCR.Core.Models.Equipments
{
    /// <summary>
    /// Quản lí vật tư không tiêu hao
    /// </summary>
    public class MaterialManagement : AuditedEntityUser, IIsUsing
    {
        /// <summary>
        /// Id vật tư không tiêu hao
        /// </summary>
        public Guid MaterialId { get; set; }

        /// <summary>
        /// Vật tư không tiêu hao
        /// </summary>
        public virtual Material Material { get; set; }

        /// <summary>
        /// Id tổ quản lí
        /// </summary>
        public Guid GroupId { get; set; }

        /// <summary>
        /// Tổ quản lí
        /// </summary>
        public virtual Group Group { get; set; }

        /// <summary>
        /// Id nhân viên quản lí
        /// </summary>
        public Guid ManagementId { get; set; }

        /// <summary>
        /// Nhân viên quản lí
        /// </summary>
        public virtual Staff Management { get; set; }

        /// <summary>
        /// Id khoa phụ trách sử dụng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Khoa phụ trách sử dụng
        /// </summary>
        public virtual Department Department { get; set; }

        /// <summary>
        /// Id người phụ trách sử dụng
        /// </summary>
        public Guid UsingStaffId { get; set; }

        /// <summary>
        /// Người phụ trách sử dụng
        /// </summary>
        public virtual Staff UsingStaff { get; set; }

        public bool IsUsing { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public Guid StorageId { get; set; }

        /// <summary>
        /// Kho
        /// </summary>
        public virtual Storage Storage { get; set; }
    }
}
