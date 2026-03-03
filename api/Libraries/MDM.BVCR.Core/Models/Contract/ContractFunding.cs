using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class ContractFunding : AuditedEntity
    {
        
        public Guid ContractId { get; set; }

        public Guid FundingSourceId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public virtual Contract Contract { get; set; }
        public virtual FundingSource FundingSource { get; set; }
    }
}
