using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class AcceptanceDetail : AuditedEntity
    {  
        public Guid AcceptanceId { get; set; }
        public virtual Acceptance Acceptance { get; set; }
        public Guid ContractDetailId { get; set; }
        public virtual ContractDetail ContractDetail { get; set; }
        public int Quantity { get; set; }
        
        [StringLength(512, MinimumLength = 0)]
        public string Note { get; set; } 
         
        
    }
}
