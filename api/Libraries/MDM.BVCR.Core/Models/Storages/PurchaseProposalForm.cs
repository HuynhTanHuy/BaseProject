using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Utility.Enums.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Phiếu đề nghị mua hàng
    /// </summary>
    public class PurchaseProposalForm : AuditedEntityUser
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
        /// Số chứng từ
        /// </summary>
        [Required]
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
        public virtual Department Department { get; set; }

        /// <summary>
        /// Loại phiếu
        /// </summary>
        public PurchaseProposalType Type { get; set; }

        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public PurchaseProposalFormStatus? Status { get; set; }

        /// <summary>
        /// Id Người lập phiếu
        /// </summary>
        public Guid ProposalStaffId { get; set; }

        /// <summary>
        /// Người lập phiếu
        /// </summary>
        public virtual Staff ProposalStaff { get; set; }

        /// <summary>
        /// Id Người duyệt phiếu
        /// </summary>
        public Guid? ApprovalStaffId { get; set; }

        /// <summary>
        /// Người duyệt phiếu
        /// </summary>
        public virtual Staff ApprovalStaff { get; set; }

        /// <summary>
        /// Người duyệt hồ sơ
        /// </summary>
        public Guid? ApprovalProfileStaffId { get; set; }

        /// <summary>
        /// Người duyệt hồ sơ
        /// </summary>
        public virtual Staff ApprovalProfileStaff { get; set; }

        /// <summary>
        /// Id Tổ trưởng duyệt hồ sơ
        /// </summary>
        public Guid? GroupLeaderId { get; set; }

        /// <summary>
        /// Tổ trưởng duyệt hồ sơ
        /// </summary>
        public virtual Staff GroupLeader { get; set; }

        /// <summary>
        /// Id Kỹ sư lập hồ sơ
        /// </summary>
        public Guid? EngineerId { get; set; }

        /// <summary>
        /// Kỹ sư lập hồ sơ
        /// </summary>
        public virtual Staff Engineer { get; set; }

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
        public virtual ICollection<PurchaseProposalFormDetail> Details { get; set; }
        public PurchaseProposalForm()
        {
            Details = [];
        }
    }
}
