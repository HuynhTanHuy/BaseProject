using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class LiquidationContract : AuditedEntity
    {
        public Guid ContractId { get; set; }
        public DateTime DocumentDate { get; set; }
        public string BankAccount { get; set; }
        public string No { get; set; }
        [Column(TypeName = "decimal(18,0)")] 
        public decimal TotalLiquidationAmount { get; set; }
        public string Note { get; set; }
        public virtual Contract Contract { get; set; }
        public virtual ICollection<LiquidationContractDetail> Details { get; set; }  
    }
}
