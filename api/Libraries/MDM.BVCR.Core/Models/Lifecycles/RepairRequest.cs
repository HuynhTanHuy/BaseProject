using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Files;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Utility.Enums.Lifecycles;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    /// <summary>
    /// Yêu cầu sửa chữa
    /// </summary>
    public class RepairRequest : AuditedEntityUser
    {
        /// <summary>
        /// Mô tả biểu hiện lỗi
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Id Thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Thiết bị
        /// </summary>
        public virtual Equipment Equipment { get; set; }

        /// <summary>
        /// Id người lập phiếu
        /// </summary>
        public Guid CreationStaffId { get; set; }

        /// <summary>
        /// Người lập phiếu
        /// </summary>
        public virtual Staff CreationStaff { get; set; }

        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public RepairRequestStatus Status { get; set; }

        /// <summary>
        /// Mức độ cấp thiết
        /// </summary>
        public UrgencyLevel Level { get; set; }

        /// <summary>
        /// Id Người tiếp nhận
        /// </summary>
        public Guid? ReceiverId { get; set; }

        /// <summary>
        /// Người tiếp nhận
        /// </summary>
        public virtual Staff Receiver { get; set; }

        /// <summary>
        /// Ngày nhận
        /// </summary>
        public DateTime? ReceivedDate { get; set; }
        /// <summary>
        /// Id Người phân công
        /// </summary>
        public Guid? AssignerId { get; set; }

        /// <summary>
        /// Người phân công
        /// </summary>
        public virtual Staff Assigner { get; set; }

        /// <summary>
        /// Id Kỹ sư khảo sát
        /// </summary>
        public Guid? SurveyEngineerId { get; set; }

        /// <summary>
        /// Kỹ sư khảo sát
        /// </summary>
        public virtual Staff SurveyEngineer { get; set; }

        /// <summary>
        /// Nội dung khảo sát
        /// </summary>
        public string SurveyContent { get; set; }

        /// <summary>
        /// Thời gian khảo sát
        /// </summary>
        public DateTime? SurveyDate { get; set; }

        /// <summary>
        /// Lượt sửa chữa
        /// </summary>
        public virtual ICollection<RepairHit> Hits { get; set; }

        /// <summary>
        /// Tài liệu yêu cầu sữa chữa
        /// </summary>
        public virtual ICollection<RepairRequestFile> Files { get; set; }

        /// <summary>
        /// Thuê đơn vị bên ngoài
        /// </summary>
        public bool IsOutsource { get; set; }

        /// <summary>
        /// Có hồ sơ mua sắm
        /// </summary>
        public bool HasPurchaseDocument { get; set; }

        /// <summary>
        /// Đánh giá phiếu yêu cầu sửa chữa
        /// </summary>
        public RepairRequestReview? Review { get; set; }

        /// <summary>
        /// Id người duyệt đánh giá
        /// </summary>
        public Guid? ReviewApproverId { get; set; }

        /// <summary>
        /// Người duyệt đánh giá
        /// </summary>
        public virtual Staff ReviewApprover { get; set; }

        /// <summary>
        /// Thời gian duyệt đánh giá
        /// </summary>
        public DateTime? ReviewApprovalDate { get; set; }

        /// <summary>
        /// Thời gian hẹn đơn vị bên ngoài
        /// </summary>
        public DateTime? ExternalUnitAppointmentDate { get; set; }

        /// <summary>
        /// Id điều chuyển thiết bị
        /// </summary>
        public Guid? EquipmentMovingId { get; set; }

        /// <summary>
        /// Dự trù vật tư sửa chữa
        /// </summary>
        public virtual ICollection<RepairPlanning> Plannings { get; set; }

        /// <summary>
        /// Id phiếu xuất kho
        /// </summary>
        public Guid? GoodsDeliveryNoteId { get; set; }

        /// <summary>
        /// Phiếu xuất kho
        /// </summary>
        public virtual GoodsDeliveryNote GoodsDeliveryNote { get; set; }

        /// <summary>
        /// Id lượt bảo trì
        /// </summary>
        public Guid? MaintenanceHitId { get; set; }

        /// <summary>
        /// Lượt bảo trì
        /// </summary>
        public virtual MaintenanceHit MaintenanceHit { get; set; }

        /// <summary>
        /// Id lượt kiểm định
        /// </summary>
        public Guid? InspectionHitId { get; set; }

        /// <summary>
        /// Lượt kiểm định
        /// </summary>
        public virtual InspectionHit InspectionHit { get; set; }

        public RepairRequest()
        {
            Hits = [];
            Files = [];
        }

        /// <summary>
        /// Id Kỹ sư khảo sát
        /// </summary>
        public Guid? Survey1EngineerId { get; set; }

        /// <summary>
        /// Kỹ sư khảo sát
        /// </summary>
        public virtual Staff Survey1Engineer { get; set; }
        /// <summary>
        /// Nội dung khảo sát
        /// </summary>
        public string Survey1Content { get; set; }

        /// <summary>
        /// Thời gian khảo sát
        /// </summary>
        public DateTime? Survey1Date { get; set; }

        /// <summary>
        /// Đánh giá phiếu yêu cầu sửa chữa
        /// </summary>
        public RepairRequestReview? Review1 { get; set; }

        /// <summary>
        /// Id người duyệt đánh giá
        /// </summary>
        public Guid? Review1ApproverId { get; set; }

        /// <summary>
        /// Người duyệt đánh giá
        /// </summary>
        public virtual Staff Review1Approver { get; set; }

        /// <summary>
        /// Thời gian duyệt đánh giá
        /// </summary>
        public DateTime? Review1ApprovalDate { get; set; }

        /// <summary>
        /// Id Kỹ sư khảo sát
        /// </summary>
        public Guid? Survey2EngineerId { get; set; }

        /// <summary>
        /// Kỹ sư khảo sát
        /// </summary>
        public virtual Staff Survey2Engineer { get; set; }

        /// <summary>
        /// Nội dung khảo sát
        /// </summary>
        public string Survey2Content { get; set; }

        /// <summary>
        /// Thời gian khảo sát
        /// </summary>
        public DateTime? Survey2Date { get; set; }

        /// <summary>
        /// Đánh giá phiếu yêu cầu sửa chữa
        /// </summary>
        public RepairRequestReview? Review2 { get; set; }

        /// <summary>
        /// Id người duyệt đánh giá
        /// </summary>
        public Guid? Review2ApproverId { get; set; }

        /// <summary>
        /// Người duyệt đánh giá
        /// </summary>
        public virtual Staff Review2Approver { get; set; }

        /// <summary>
        /// Thời gian duyệt đánh giá
        /// </summary>
        public DateTime? Review2ApprovalDate { get; set; }
    }
}