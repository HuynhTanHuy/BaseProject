using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Suppliers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class ContractSupplier : AuditedEntity
    {
        public Guid SupplierId { get; set; }
        
        public Guid ContractId { get; set; }
        
        public int Order { get; set; }
        
        public bool IsLead { get; set; }
        public virtual Contract Contract { get; set; }    
        public virtual Supplier Supplier { get; set; }    
    }
}
