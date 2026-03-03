using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Hospitals
{
    /// <summary>
    /// Nhân viên
    /// </summary>
    public class Staff : AuditedEntityUser
    {
        /// <summary>
        /// Mã nhân viên
        /// </summary>
        [Required]
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Id khoa phòng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Khoa phòng
        /// </summary>
        public virtual Department Department { get; set; }

        /// <summary>
        /// Id tổ
        /// </summary>
        public Guid? GroupId { get; set; }

        /// <summary>
        /// Tổ
        /// </summary>      
        public virtual Group Group { get; set; }

        /// <summary>
        /// Id Chức vụ
        /// </summary>
        public Guid PositionId { get; set; }

        /// <summary>
        /// Chức vụ
        /// </summary>
        public virtual Position Position { get; set; }

        /// <summary>
        /// Id tài khoản
        /// </summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Tài khoản
        /// </summary>
        public virtual ApplicationUser User { get; set; }

        /// <summary>
        /// Ảnh đại diện
        /// </summary>
        public string Image { get; set; }

        [Required]
        [StringLength(1, MinimumLength = 0)]
        public string Gender { get; set; }
        public bool IsEngineer { get; set; }
        public bool IsSigner { get; set; }
        
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; } 
    }
}
