using MDM.BVCR.Utility.Enums.Lifecycles;
using Microsoft.AspNetCore.Http;

namespace MDM.BVCR.Domain.PostViewModels.Lifecycles
{
    /// <summary>
    /// Yêu cầu sửa chữa
    /// </summary>
    public class PostRepairRequestViewModel
    {
        /// <summary>
        /// Mô tả biểu hiện lỗi
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Id người lập phiếu
        /// </summary>
        public Guid CreationStaffId { get; set; }

        /// <summary>
        /// Mức độ cấp thiết
        /// </summary>
        public UrgencyLevel Level { get; set; }

        /// <summary>
        /// Hình ảnh
        /// </summary>
        //public List<IFormFile> Files { get; set; }
        public List<string> Files { get; set; }
    }

    public class ReceiveRepairRequestViewModel
    {
        /// <summary>
        /// Id người tiếp nhận
        /// </summary>
        public Guid ReceiverId { get; set; }

        /// <summary>
        /// Ngày tiếp nhận
        /// </summary>
        public DateTime? ReceivedDate { get; set; }

    }

    public class AssignRepairRequestViewModel
    {
        /// <summary>
        /// Id Người phân công
        /// </summary>
        public Guid? AssignerId { get; set; }
        /// <summary>
        /// Id Kỹ sư khảo sát
        /// </summary>
        public Guid SurveyEngineerId { get; set; }
    }

    public class SurveyRepairRequestViewModel
    {
        /// <summary>
        /// Thời gian khảo sát
        /// </summary>
        public DateTime SurveyDate { get; set; }

        /// <summary>
        /// Nội dung khảo sát
        /// </summary>
        public string SurveyContent { get; set; }

        /// <summary>
        /// Đánh giá
        /// </summary>
        public RepairRequestReview Review { get; set; }
    }

    public class ApproveReviewRepairRequestViewModel
    {
        /// <summary>
        /// Id người duyệt đánh giá
        /// </summary>
        public Guid ReviewApproverId { get; set; }

        /// <summary>
        /// Thời gian duyệt đánh giá
        /// </summary>
        public DateTime ReviewApprovalDate { get; set; }

        /// <summary>
        /// Đã duyệt
        /// </summary>
        public bool IsApproved { get; set; }
    }

    public class PlanRepairRequestViewModel
    {
        public bool HasPurchaseDocument { get; set; }
        public string MaterialsRequiredForPurchase { get; set; }
        public List<PostPlanningMaterialViewModel> PlanningMaterials { get; set; }
    }
}
