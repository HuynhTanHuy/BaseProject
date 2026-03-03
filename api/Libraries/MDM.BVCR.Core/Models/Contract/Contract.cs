using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Core.Models.Suppliers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class Contract : AuditedEntity
    {
        public string No { get; set; }
                
        [Column(TypeName = "decimal(18,0)")]
        public decimal TotalAmount { get; set; }
        
        [Column(TypeName = "decimal(18,0)")]
        public decimal AdvanceAmount { get; set; }
        
        public DateTime? SignedDate { get; set; }
        
        public DateTime? EffectiveFrom { get; set; }
        
        public DateTime? EffectiveTo { get; set; }

        public string PartnerDisplayName { get; set; }
        public int PaymentTermDays { get; set; }
        public Guid? RepId { get; set; }
        public virtual Staff Rep { get; set; }
        public Guid? StatusId { get; set; }
        public virtual ContractStatus Status { get; set; }
        public Guid? PaymentMethodId { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }
        public Guid? TypeId { get; set; }
        public virtual ContractType Type { get; set; }
        public Guid? PartnerTypeId { get; set; }
        public virtual PartnerType PartnerType { get; set; }
        public Guid? SupplierBankAccountId { get; set; }
        public virtual SupplierBankAccount SupplierBankAccount { get; set; }
        public virtual ICollection<ContractDetail> Details { get; set; }
        public virtual ICollection<ContractFunding> Fundings { get; set; }
        public virtual ICollection<ContractSupplier> Suppliers { get; set; }
        public virtual ICollection<LiquidationContract> LiquidationContracts { get; set; }
        public virtual ICollection<Invoice> Invoices { get; set; }
        public virtual ICollection<PaymentRequest> PaymentRequests { get; set; } 
        public virtual ICollection<AdvancePaymentRequest> AdvancePaymentRequests { get; set; } 
        public virtual ICollection<Acceptance> Acceptances { get; set; }
    }
}
