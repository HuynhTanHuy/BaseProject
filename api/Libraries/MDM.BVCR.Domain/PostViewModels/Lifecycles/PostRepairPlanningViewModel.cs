using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    public class PostRepairPlanningViewModel
    {

        /// <summary>
        /// Id phiếu yêu cầu sữa chữa
        /// </summary>
        public Guid RepairRequestId { get; set; }

        /// <summary>
        /// Vật tư yêu cầu mua sắm
        /// </summary>
        public string MaterialsRequiredForPurchase { get; set; }

        /// <summary>
        /// Danh sách vật tư
        /// </summary>
        public List<PostPlanningMaterialViewModel> Materials { get; set; }
    }

    public class ApproveRepairPlanningViewModel
    {
        public bool? IsApproved { get; set; }
        /// <summary>
        /// Id người duyệt
        /// </summary>
        public Guid? ApproverId { get; set; }

        /// <summary>
        /// Ngày duyệt
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// Lý do không duyệt
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// Phương án giải quyết dự trù vật tư sửa chữa
        /// </summary>
        public RepairPlannningSolution? Solution { get; set; }
    }
}
