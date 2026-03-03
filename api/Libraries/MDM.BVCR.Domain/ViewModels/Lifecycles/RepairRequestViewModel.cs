using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Menus;
using MDM.BVCR.Utility.Enums.Equipments;
using MDM.BVCR.Utility.Enums.Lifecycles;

namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    /// <summary>
    /// Yêu cầu sửa chữa
    /// </summary>
    public class RepairRequestViewModel : ViewModelEntityUser
    {
        public string RepairButton { get; set; }
        /// <summary>
        /// Mô tả biểu hiện lỗi
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// Nước sản xuất
        /// </summary>
        public string EquipmentCountry { get; set; }

        /// <summary>
        /// Hãng của thiết bị
        /// </summary>
        public string EquipmentManufacture { get; set; }

        /// <summary>
        /// Model của thiết bị
        /// </summary>
        public string EquipmentBrand { get; set; }

        /// <summary>
        /// Ngày đưa vào sử dụng
        /// </summary>
        public string UseDate { get; set; }

        /// <summary>
        /// Ngày đưa vào sử dụng
        /// </summary>
        public DateTime? ReceivedDate { get; set; }

        /// <summary>
        /// Id người lập phiếu (Người gửi)
        /// Mã thiết bị
        /// </summary>
        public string EquipmentCode { get; set; }

        /// <summary>
        /// Ảnh thiết bị
        /// </summary>
        public string EquipmentImage { get; set; }
        public string EquipmentStatus { get; set; }

        /// <summary>
        /// Tình trạng thiết bị
        /// </summary>
        public string EquipmentCondition { get; set; }

        /// <summary>
        /// Id Người lập phiếu
        /// </summary>
        public Guid CreationStaffId { get; set; }

        /// <summary>
        /// Người lập phiếu (Người gửi)
        /// </summary>
        public string CreationStaffName { get; set; }

        /// <summary>
        /// Khoa gửi
        /// </summary>
        public string CreationDepartment { get; set; }

        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Mức độ cấp thiết
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// Id người tiếp nhận
        /// </summary>
        public Guid? ReceiverId { get; set; }

        /// <summary>
        /// Người tiếp nhận
        /// </summary>
        public string ReceiverName { get; set; }
        /// <summary>
        /// Id Người phân công
        /// </summary>
        public Guid? AssignerId { get; set; }

        /// <summary>
        /// Người phân công
        /// </summary>
        public string AssignerName { get; set; }

        /// <summary>
        /// Id Kỹ sư khảo sát
        /// </summary>
        public Guid? SurveyEngineerId { get; set; }

        /// <summary>
        /// Kỹ sư khảo sát
        /// </summary>
        public string SurveyEngineerName { get; set; }

        /// <summary>
        /// Nội dung khảo sát
        /// </summary>
        public string SurveyContent { get; set; }

        /// <summary>
        /// Thời gian khảo sát
        /// </summary>
        public DateTime? SurveyDate { get; set; }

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
        public string Review { get; set; }

        /// <summary>
        /// Id người duyệt đánh giá
        /// </summary>
        public Guid? ReviewApproverId { get; set; }

        /// <summary>
        /// Người duyệt đánh giá
        /// </summary>
        public string ReviewApproverName { get; set; }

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
        /// Id phiếu xuất kho
        /// </summary>
        public Guid? GoodsDeliveryNoteId { get; set; }

        /// <summary>
        /// Id lượt bảo trì
        /// </summary>
        public Guid? MaintenanceHitId { get; set; }

        /// <summary>
        /// Id lượt kiểm định
        /// </summary>
        public Guid? InspectionHitId { get; set; }
        public List<UploadFileInfoViewModel> Files { get; set; }
        /// <summary>
        /// Id Kỹ sư khảo sát
        /// </summary>
        public Guid? Survey1EngineerId { get; set; }

        /// <summary>
        /// Kỹ sư khảo sát
        /// </summary>
        public string Survey1EngineerName { get; set; }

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
        public string Review1 { get; set; }

        /// <summary>
        /// Id người duyệt đánh giá
        /// </summary>
        public Guid? Review1ApproverId { get; set; }

        /// <summary>
        /// Người duyệt đánh giá
        /// </summary>
        public string Review1ApproverName { get; set; }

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
        public string Survey2EngineerName { get; set; }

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
        public string Review2 { get; set; }

        /// <summary>
        /// Id người duyệt đánh giá
        /// </summary>
        public Guid? Review2ApproverId { get; set; }

        /// <summary>
        /// Người duyệt đánh giá
        /// </summary>
        public string Review2ApproverName { get; set; }

        /// <summary>
        /// Thời gian duyệt đánh giá
        /// </summary>
        public DateTime? Review2ApprovalDate { get; set; }

    }
}
