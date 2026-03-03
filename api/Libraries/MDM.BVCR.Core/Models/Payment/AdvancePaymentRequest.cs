using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Suppliers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Payment
{
    public class AdvancePaymentRequest : AuditedEntity
    {
        public DateTime RequestDate { get; set; }
        
        [StringLength(64, MinimumLength = 0)]
        public string No { get; set; }
        
        [Column(TypeName = "decimal(5,2)")] 
        public decimal AdvanceRate { get; set; }
         
        [Column(TypeName = "decimal(18,2)")] 
        public decimal AdvanceAmount { get; set; }
        
        public DateTime DueDate { get; set; }
        
        [StringLength(512, MinimumLength = 0)]
        public string? Note { get; set; }
        
        public DateTime? SignDate { get; set; } 
        public bool IsSign { get; set; }

        public Guid? RequesterId { get; set; }
        
        public Guid? ContractId { get; set; }

        public Guid? SupplierBankAccountId { get; set; }

        public virtual SupplierBankAccount SupplierBankAccount { get; set; }

        public virtual Contract.Contract Contract { get; set; } 

        public virtual Staff Requester { get; set; }

    }
}
