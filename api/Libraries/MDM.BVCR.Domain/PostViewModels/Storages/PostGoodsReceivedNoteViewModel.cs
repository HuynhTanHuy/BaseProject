using MDM.BVCR.Utility.Enums.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostGoodsReceivedNoteViewModel
    {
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
        /// Ngày nhập kho
        /// </summary>
        public DateTime? ReceivingDate { get; set; }

        /// <summary>
        /// Id Khoa yêu cầu
        /// </summary>
        public Guid? RequestDepartmentId { get; set; }

        /// <summary>
        /// Loại phiếu
        /// </summary>
        public Guid? TypeId { get; set; }

        /// <summary>
        /// Id quyết định thầu
        /// </summary>
        public Guid? BiddingPackageId { get; set; }

        /// <summary>
        /// Id Nhà cung cấp
        /// </summary>
        public Guid? SupplierId { get; set; }

        /// <summary>
        /// Id kho
        /// </summary>
        public Guid StorageId { get; set; }

        /// <summary>
        /// Danh sách thiết bị
        /// </summary>
        public List<PostGoodsReceivedNoteEquipmentViewModel> Equipments { get; set; } = [];

        /// <summary>
        /// Danh sách vật tư không tiêu hao
        /// </summary>
        public List<PostGoodsReceivedNoteMaterialViewModel> Materials { get; set; } = [];

        /// <summary>
        /// Danh sách vật tư tiêu hao
        /// </summary>
        public List<PostGoodsReceivedNoteConsumableMaterialViewModel> ConsumableMaterials { get; set; } = [];
        /// <summary>
        /// Lý do từ chối
        /// </summary>
        public string NotApprovedReason { get; set; }

        /// <summary>
        /// Id người duyệt
        /// </summary>
        public Guid? ApprovalStaffId { get; set; }

        /// <summary>
        /// Ngày duyệt
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// Ngày bàn giao
        /// </summary>
        public DateTime? HandoverDate { get; set; }

        /// <summary>
        /// Id Người bàn giao
        /// </summary>
        public Guid? HandoverStaffId { get; set; }

        /// <summary>
        /// Id Người nhận bàn giao
        /// </summary>
        public Guid? AssigneeId { get; set; }

        /// <summary>
        /// Id Nơi nhận bàn giao
        /// </summary>
        public Guid? HandoverDepartmentId { get; set; }
        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public GoodsReceivedNoteStatus Status { get; set; }
    }

    public class ApproveGoodsReceivedNoteViewModel
    {
        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public GoodsReceivedNoteStatus Status { get; set; }

        /// <summary>
        /// Lý do không duyệt
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Id người duyệt
        /// </summary>
        public Guid StaffId { get; set; }

        /// <summary>
        /// Ngày duyệt
        /// </summary>
        public DateTime Date { get; set; }
    }

    public class HandoverGoodsReceivedNoteViewModel
    {
        /// <summary>
        /// Ngày bàn giao
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Id Người bàn giao
        /// </summary>
        public Guid? HandoverStaffId { get; set; }

        /// <summary>
        /// Id Người nhận bàn giao
        /// </summary>
        public Guid? AssigneeId { get; set; }

        /// <summary>
        /// Id Nơi nhận bàn giao
        /// </summary>
        public Guid? HandoverDepartmentId { get; set; }

        /// <summary>
        /// Danh sách thiết bị
        /// </summary>
        public List<PostGoodsReceivedNoteEquipmentViewModel> Equipments { get; set; }

        /// <summary>
        /// Danh sách vật tư không tiêu hao
        /// </summary>
        public List<PostGoodsReceivedNoteMaterialViewModel> Materials { get; set; }

        /// <summary>
        /// Danh sách vật tư tiêu hao
        /// </summary>
        public List<PostGoodsReceivedNoteConsumableMaterialViewModel> ConsumableMaterials { get; set; }
    }
}
