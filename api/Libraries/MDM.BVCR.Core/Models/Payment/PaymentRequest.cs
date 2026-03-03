using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Suppliers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Payment
{
    public class PaymentRequest : AuditedEntity
    {
        [StringLength(64, MinimumLength = 0)]
        public string No { get; set; }
        
        public DateTime? RequestDate { get; set; }
        public DateTime? ExpectedPaymentDeadline { get; set; }

        [StringLength(512, MinimumLength = 0)]
        public string Content { get; set; }
        
        public DateTime? FromDate { get; set; } 
        public DateTime? ToDate { get; set; } 
        
        [Column(TypeName = "decimal(18,2)")] 
        public decimal TotalAmount { get; set; }
        
        [Column(TypeName = "decimal(18,2)")] 
        public decimal AdvanceDeductedAmount { get; set; }
        
        [Column(TypeName = "decimal(18,2)")] 
        public decimal ActualPaymentAmount { get; set; }
        
        [StringLength(512, MinimumLength = 0)]
        public string Note { get; set; }
        
        public DateTime? SignDate { get; set; } 
        public bool IsSign { get; set; }
        
        public Guid ContractId { get; set; }
        public virtual Contract.Contract Contract { get; set; }

        public Guid? RequesterId { get; set; }
        public virtual Staff Requester { get; set; }

        public Guid? PaymentMethodId { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }

        public Guid? DepartmentId { get; set; }
        public virtual Department Department { get; set; }

        public Guid? SupplierBankAccountId { get; set; }
        public virtual SupplierBankAccount SupplierBankAccount { get; set; }

        public virtual ICollection<PaymentRequestInvoice> PaymentRequestInvoices { get; set; } 
    }
}
