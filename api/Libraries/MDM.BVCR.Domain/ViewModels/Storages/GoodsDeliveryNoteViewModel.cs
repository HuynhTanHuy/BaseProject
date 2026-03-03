using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    /// <summary>
    /// Phiếu xuất kho
    /// </summary>
    public class GoodsDeliveryNoteViewModel : ViewModelEntityUser
    {
        /// <summary>
        /// Mã phiếu
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên phiếu
        /// </summary>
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
        public string RequestDepartmentName { get; set; }

        /// <summary>
        /// Loại phiếu
        /// </summary>
        public Guid? TypeId { get; set; }
        public string TypeName { get; set; }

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
        public string ApprovalStaffName { get; set; }

        /// <summary>
        /// Id Người bàn giao 
        /// </summary>
        public Guid? HandoverStaffId { get; set; }

        /// <summary>
        /// Người bàn giao 
        /// </summary>
        public string HandoverStaffName { get; set; }

        /// <summary>
        /// Id Người nhận bàn giao
        /// </summary>
        public Guid? AssigneeId { get; set; }

        /// <summary>
        /// Người nhận bàn giao
        /// </summary>
        public string AssigneeName { get; set; }

        /// <summary>
        /// Id Nơi nhận bàn giao
        /// </summary>
        public Guid? HandoverDepartmentId { get; set; }

        /// <summary>
        /// Nơi nhận bàn giao
        /// </summary>
        public string HandoverDepartmentName { get; set; }

        /// <summary>
        /// Id quyết định thầu
        /// </summary>
        public Guid? BiddingPackageId { get; set; }

        /// <summary>
        /// Quyết định thầu
        /// </summary>
        public string DecisionNumber { get; set; }

        /// <summary>
        /// Id đơn vị nhận
        /// </summary>
        public Guid? SupplierId { get; set; }

        /// <summary>
        /// Đơn vị nhận
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public Guid StorageId { get; set; }

        /// <summary>
        /// Tên kho
        /// </summary>
        public string StorageName { get; set; }

        /// <summary>
        /// Id phiếu yêu cầu sửa chữa
        /// </summary>
        public Guid? RepairRequestId { get; set; }
        public List<GoodsDeliveryNoteEquipmentViewModel> Equipments { get; set; }
        public List<GoodsDeliveryNoteMaterialViewModel> Materials { get; set; }
        public List<GoodsDeliveryNoteConsumableMaterialViewModel> ConsumableMaterials { get; set; }
    }
}
