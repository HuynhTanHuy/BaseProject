using MDM.BVCR.Utility.Enums.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostPurchaseProposalFormViewModel
    {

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
        /// Id Khoa đề nghị
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Loại phiếu
        /// </summary>
        public PurchaseProposalType Type { get; set; }

        /// <summary>
        /// Id Người lập phiếu
        /// </summary>
        public Guid ProposalStaffId { get; set; }

        /// <summary>
        /// Ngày lập phiếu
        /// </summary>
        public DateTime ProposalDate { get; set; }
        
        /// <summary>
        /// Id Người duyệt phiếu
        /// </summary>
        public Guid? ApprovalStaffId { get; set; }
        
        /// <summary>
        /// Người duyệt hồ sơ
        /// </summary>
        public Guid? ApprovalProfileStaffId { get; set; }
        
        /// <summary>
        /// Id Tổ trưởng duyệt hồ sơ
        /// </summary>
        public Guid? GroupLeaderId { get; set; }
        
        /// <summary>
        /// Id Kỹ sư lập hồ sơ
        /// </summary>
        public Guid? EngineerId { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public PurchaseProposalFormStatus Status { get; set; }
        
        public List<PostPurchaseProposalFormDetailViewModel> Details { get; set; }
    }

    public class UpdatePurchaseProposalFormStatusViewModel
    {
        /// <summary>
        /// Trạng thái phiếu
        /// </summary>
        public PurchaseProposalFormStatus Status { get; set; }

        /// <summary>
        /// Lý do từ chối
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Id người duyệt
        /// </summary>
        public Guid? StaffId { get; set; } 

        /// <summary>
        /// Ngày duyệt
        /// </summary>
        public DateTime Date { get; set; }
    }
}
