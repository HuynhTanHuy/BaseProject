using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Payment
{
    public class PaymentRequestInvoice : AuditedEntity
    {
        [Column(TypeName = "decimal(18,2)")] 
        public decimal PaymentAmount { get; set; }
        
        public Guid PaymentRequestId { get; set; }
        public Guid InvoiceId { get; set; }
        
        public virtual Invoice Invoice { get; set; } 
        public virtual PaymentRequest PaymentRequest { get; set; } 
    }
}
