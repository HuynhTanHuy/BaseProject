using MDM.BVCR.Core.Models.Payment;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Hospitals
{
    /// <summary>
    /// Khoa phòng
    /// </summary>
    public class Department : AuditedEntity
    {
        /// <summary>
        /// Mã khoa phòng
        /// </summary>
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên khoa phòng
        /// </summary>
        [Required]
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Tên lãnh đạo
        /// </summary>
        [StringLength(50, MinimumLength = 0)]
        public string Leader { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        /// <summary>
        /// Id bệnh viện
        /// </summary>
        public Guid HospitalId { get; set; }

        /// <summary>
        /// Bệnh viện
        /// </summary>
        public virtual Hospital Hospital { get; set; }
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; }
    }
}
