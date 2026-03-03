using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class Acceptance : AuditedEntity
    {  
        [StringLength(64, MinimumLength = 0)]
        public string No { get; set; }
        public Guid ContractId { get; set; }
        
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? DocumentDate { get; set; }
        [StringLength(256, MinimumLength = 0)]
        public string Location { get; set; }
        [StringLength(512, MinimumLength = 0)]
        public string Note { get; set; }
        public virtual Contract Contract { get; set; }    
        public virtual ICollection<AcceptanceDetail> Details { get; set; } 
    }
}
