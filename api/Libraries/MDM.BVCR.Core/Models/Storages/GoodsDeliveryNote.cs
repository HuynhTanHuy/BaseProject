using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Utility.Enums.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Phiếu xuất kho
    /// </summary>
    public class GoodsDeliveryNote : AuditedEntityUser
    {
        /// <summary>
        /// Mã phiếu
        /// </summary>
        [Required]
        public string Code { get; set; }

        /// <summary>
        /// Tên phiếu
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Số hóa đơn
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Nội dung
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Vị trí đặt thiết bị
        /// </summary>
        public string EquipmentLocation { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Lí do không duyệt
        /// </summary>
        public string NotApprovedReason { get; set; }

        /// <summary>
        /// Ngày duyệt phiếu
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// Ngày xuất kho
        /// </summary>
        public DateTime? ReleasingDate { get; set; }

        /// <summary>
        /// Ngày bàn giao
        /// </summary>
        public DateTime? HandoverDate { get; set; }

        /// <summary>
        /// Id Khoa yêu cầu
        /// </summary>
        public Guid? RequestDepartmentId { get; set; }

        /// <summary>
        /// Khoa yêu cầu
        /// </summary>
        public virtual Department RequestDepartment { get; set; }

        /// <summary>
        /// Loại phiếu
        /// </summary>
        public Guid? TypeId { get; set; }
        public virtual GoodsDeliveryNoteType Type { get; set; }

        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public GoodsDeliveryNoteStatus Status { get; set; }

        /// <summary>
        /// Id Người duyệt phiếu
        /// </summary>
        public Guid? ApprovalStaffId { get; set; }

        /// <summary>
        /// Người duyệt phiếu
        /// </summary>
        public virtual Staff ApprovalStaff { get; set; }

        /// <summary>
        /// Id Người bàn giao 
        /// </summary>
        public Guid? HandoverStaffId { get; set; }

        /// <summary>
        /// Người bàn giao 
        /// </summary>
        public virtual Staff HandoverStaff { get; set; }

        /// <summary>
        /// Id Người nhận bàn giao
        /// </summary>
        public Guid? AssigneeId { get; set; }

        /// <summary>
        /// Người nhận bàn giao
        /// </summary>
        public virtual Staff Assignee { get; set; }

        /// <summary>
        /// Id Nơi nhận bàn giao
        /// </summary>
        public Guid? HandoverDepartmentId { get; set; }

        /// <summary>
        /// Nơi nhận bàn giao
        /// </summary>
        public virtual Department HandoverDepartment { get; set; }

        /// <summary>
        /// Id quyết định thầu
        /// </summary>
        public Guid? BiddingPackageId { get; set; }

        /// <summary>
        /// Quyết định thầu
        /// </summary>
        public virtual BiddingPackage BiddingPackage { get; set; }

        /// <summary>
        /// Id Nhà cung cấp
        /// </summary>
        public Guid? SupplierId { get; set; }

        /// <summary>
        /// Nhà cung cấp
        /// </summary>
        public virtual Supplier Supplier { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public Guid StorageId { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public virtual Storage Storage { get; set; }

        /// <summary>
        /// Danh sách thiết bị
        /// </summary>
        public virtual ICollection<GoodsDeliveryNoteEquipment> Equipments { get; set; }

        /// <summary>
        /// Danh sách thiết bị
        /// </summary>
        public virtual ICollection<GoodsDeliveryNoteMaterial> Materials { get; set; }

        /// <summary>
        /// Danh sách thiết bị
        /// </summary>
        public virtual ICollection<GoodsDeliveryNoteConsumableMaterial> ConsumableMaterials { get; set; }

        /// <summary>
        /// Id phiếu yêu cầu sửa chữa
        /// </summary>
        public Guid? RepairRequestId { get; set; }

        /// <summary>
        /// Phiếu yêu cầu sửa chữa
        /// </summary>
        public virtual RepairRequest RepairRequest { get; set; }

        public GoodsDeliveryNote()
        {
            Equipments = [];
            Materials = [];
            ConsumableMaterials = [];
        }
    }
}
