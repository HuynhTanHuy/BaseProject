using System;

namespace MDM.BVCR.Core.Models.Suppliers
{
    /// <summary>
    /// Tài khoản ngân hàng của đối tác
    /// </summary>
    public class SupplierBankAccount : AuditedEntityUser
    {
        /// <summary>
        /// Số tài khoản
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// Tên chủ tài khoản
        /// </summary>
        public string AccountHolderName { get; set; }

        /// <summary>
        /// Tên chi nhánh
        /// </summary>
        public string BranchName { get; set; }

        public bool IsUsing { get; set; }

        public Guid SupplierId { get; set; }

        public virtual Supplier Supplier { get; set; }

        public Guid BankId { get; set; }

        public virtual Bank Bank { get; set; }

        public SupplierBankAccount()
        {
            IsUsing = true;
        }
    }
}
