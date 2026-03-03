using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    /// <summary>
    /// Dự trù vật tư sửa chữa
    /// </summary>
    public class RepairPlanning : AuditedEntityUser
    {
        /// <summary>
        /// Mã
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Id phiếu yêu cầu sữa chữa
        /// </summary>
        public Guid RepairRequestId { get; set; }

        /// <summary>
        /// Id người duyệt
        /// </summary>
        public Guid? ApproverId { get; set; }

        /// <summary>
        /// Người duyệt
        /// </summary>
        public virtual Staff Approver { get; set; }

        /// <summary>
        /// Ngày duyệt
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// Vật tư yêu cầu mua sắm
        /// </summary>
        public string MaterialsRequiredForPurchase { get; set; }

        /// <summary>
        /// Đã lập hồ sơ mua sắm
        /// </summary>
        public bool PurchaseProfileCreated { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public RepairPlanningStatus Status { get; set; }

        /// <summary>
        /// Lý do không duyệt
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// Phương án giải quyết dự trù vật tư sửa chữa
        /// </summary>
        public RepairPlannningSolution? Solution { get; set; }

        /// <summary>
        /// Vật tư dự trù
        /// </summary>
        public virtual ICollection<PlanningMaterial> Materials { get; set; }

        public RepairPlanning()
        {
            Materials = [];
        }
    }
}
