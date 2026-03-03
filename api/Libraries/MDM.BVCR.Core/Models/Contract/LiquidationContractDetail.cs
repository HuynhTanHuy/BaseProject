using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class LiquidationContractDetail : AuditedEntity
    {
        public Guid LiquidationContractId { get; set; }
        public Guid? ContractDetailId { get; set; }
        public int Quantity { get; set; }
        [Column(TypeName = "decimal(18,0)")] 
        public decimal UnitPrice { get; set; }
        [Column(TypeName = "decimal(18,0)")] 
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public virtual LiquidationContract LiquidationContract { get; set; }    
        public virtual ContractDetail ContractDetail { get; set; } 
    }
}
