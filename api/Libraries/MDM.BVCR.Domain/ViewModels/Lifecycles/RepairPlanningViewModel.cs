using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    public class RepairPlanningViewModel : ViewModelEntityUser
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
        public string ApproverName { get; set; }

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
        public string Status { get; set; }

        /// <summary>
        /// Lý do không duyệt
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// Phương án giải quyết dự trù vật tư sửa chữa
        /// </summary>
        public string Solution { get; set; }
        public List<PlanningMaterialViewModel> PlanningMaterials { get; set; }
    }
}
