using MDM.BVCR.Core.Models.BiddingPackages;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Storages;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class ContractDetail : AuditedEntity
    {
        public Guid BiddingPackageDetailId { get; set; }
        public virtual BiddingPackageDetail BiddingPackageDetail { get; set; }
        public Guid ContractId { get; set; }
        public virtual Contract Contract { get; set; }
        public string TechnicalSpec { get; set; }
        public int Quantity { get; set; }
        
        [Column(TypeName = "decimal(18,0)")] 
        public decimal UnitPrice { get; set; }
        
        [Column(TypeName = "decimal(18,0)")] 
        public decimal AmountAfterVAT { get; set; }
        
        public string Note { get; set; }
        public virtual AcceptanceDetail AcceptanceDetail { get; set; }
        public virtual LiquidationContractDetail LiquidationContractDetail { get; set; }
    }
}
