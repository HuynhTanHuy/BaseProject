using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Payment
{
    public class InvoiceDetail : AuditedEntity
    {
        
        [StringLength(128, MinimumLength = 0)]
        public string LotNo { get; set; }
        public DateTime? ExpireDate { get; set; }
        
        [StringLength(64, MinimumLength = 0)]
        public string Unit { get; set; }
        public int Quantity { get; set; }
        
        [Column(TypeName = "decimal(18,0)")] 
        public decimal UnitPrice { get; set; }
        
        [Column(TypeName = "decimal(18,0)")] 
        public decimal Amount { get; set; }
        
        [StringLength(512, MinimumLength = 0)]
        public string Note { get; set; }
        public Guid InvoiceId { get; set; }
        public virtual Invoice Invoice { get; set; }
        public Guid ContractDetailId { get; set; }
        public virtual ContractDetail ContractDetail { get; set; }    
    }
}
