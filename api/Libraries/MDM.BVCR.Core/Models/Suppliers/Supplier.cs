using MDM.BVCR.Core.Models.Contract;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Suppliers
{
    /// <summary>
    /// Đối tác
    /// </summary>
    public class Supplier : AuditedEntityUser
    {
        /// <summary>
        /// Mã đối tác
        /// </summary>
        [StringLength(15, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên đầy đủ
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên người đại điện
        /// </summary>
        public string Representative { get; set; }

        /// <summary>
        /// Chức vụ người đại diện
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Tên viết tắt
        /// </summary>
        public string Abbreviation { get; set; }

        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Số điện thoại
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Người liên hệ chính
        /// </summary>
        public string ContactPerson { get; set; }

        /// <summary>
        /// Số điện thoại người liên hệ chính
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// Id khu vực
        /// </summary>
        public Guid? PlaceId { get; set; }

        public virtual Place Place { get; set; }

        /// <summary>
        /// Thời gian hiệu lực
        /// </summary>
        public DateTime? From { get; set; }

        public DateTime? To { get; set; }

        public bool IsUsing { get; set; }

        public Guid SupplierLegalId { get; set; }
        public virtual SupplierLegal SupplierLegal { get; set; }

        public virtual ICollection<SupplierBankAccount> SupplierBankAccounts { get; set; }
    }
}
