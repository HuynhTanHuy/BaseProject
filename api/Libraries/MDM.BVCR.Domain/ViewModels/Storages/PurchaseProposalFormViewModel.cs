using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class PurchaseProposalFormViewModel : ViewModelEntityUser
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
        /// Số chứng từ
        /// </summary>
        public string Number { get; set; }

        /// <summary>
        /// Nội dung
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Lý do đề nghị
        /// </summary>
        public string ProposalReason { get; set; }

        /// <summary>
        /// Lí do trả đề nghị
        /// </summary>
        public string RejectedProposalReason { get; set; }

        /// <summary>
        /// Lí do trả hồ sơ
        /// </summary>
        public string RejectedProfileReason { get; set; }

        /// <summary>
        /// Id Khoa đề nghị
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Khoa đề nghị
        /// </summary>
        public string DepartmentName { get; set; }

        /// <summary>
        /// Loại phiếu
        /// </summary>
        public PurchaseProposalType Type { get; set; }

        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public PurchaseProposalFormStatus Status { get; set; }

        /// <summary>
        /// Id Người lập phiếu
        /// </summary>
        public Guid ProposalStaffId { get; set; }

        /// <summary>
        /// Người lập phiếu
        /// </summary>
        public string ProposalStaffName { get; set; }

        /// <summary>
        /// Id Người duyệt phiếu
        /// </summary>
        public Guid? ApprovalStaffIId { get; set; }

        /// <summary>
        /// Người duyệt phiếu
        /// </summary>
        public string ApprovalStaffName { get; set; }

        /// <summary>
        /// Id người duyệt hồ sơ
        /// </summary>
        public Guid? ApprovalProfileStaffId { get; set; }

        /// <summary>
        /// Người duyệt hồ sơ
        /// </summary>
        public string ApprovalProfileStaffName { get; set; }

        /// <summary>
        /// Id Tổ trưởng duyệt hồ sơ
        /// </summary>
        public Guid? GroupLeaderId { get; set; }

        /// <summary>
        /// Tổ trưởng duyệt hồ sơ
        /// </summary>
        public string GroupLeaderName { get; set; }


        /// <summary>
        /// Id Kĩ sư tạo hồ sơ
        /// </summary>
        public Guid? EngineerId { get; set; }

        /// <summary>
        /// Kĩ sư tạo duyệt hồ sơ
        /// </summary>
        public string EngineerName { get; set; }

        /// <summary>
        /// Ngày lập phiếu
        /// </summary>
        public DateTime ProposalDate { get; set; }

        /// <summary>
        /// Ngày lãnh đạo phòng duyệt phiếu
        /// </summary>
        public DateTime? DepartmentLeaderApprovedDate { get; set; }

        /// <summary>
        /// Ngày lãnh đạo bệnh viện duyệt phiếu
        /// </summary>
        public DateTime? HospitalLeaderApprovedDate { get; set; }

        /// <summary>
        /// Ngày tổ trưởng duyệt hồ sơ
        /// </summary>
        public DateTime? GroupLeaderApprovedProfileDate { get; set; }

        /// <summary>
        /// Ngày lãnh đạo phòng duyệt hồ sơ
        /// </summary>
        public DateTime? DepartmentLeaderApprovedProfileDate { get; set; }

        /// <summary>
        /// Ngày lãnh đạo bệnh viện duyệt hồ sơ
        /// </summary>
        public DateTime? HospitalLeaderApprovedProfileDate { get; set; }
        public List<PurchaseProposalFormDetailViewModel> Details { get; set; }

    }
}
