using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Payment
{
    public class Invoice : AuditedEntity
    {
        [StringLength(64, MinimumLength = 0)]
        public string No { get; set; }
        public DateTime? IssueDate { get; set; }
        [StringLength(256, MinimumLength = 0)]
        public string TaxAuthority { get; set; }
        [StringLength(512, MinimumLength = 0)]
        public string LookupUrl { get; set; }
        [StringLength(128, MinimumLength = 0)]
        public string LookupCode { get; set; }
        
        [Column(TypeName = "decimal(18,0)")] 
        public decimal TotalBeforeVAT { get; set; }
        
        [Column(TypeName = "decimal(5,2)")] 
        public decimal VATRate { get; set; }
        
        [Column(TypeName = "decimal(18,0)")] 
        public decimal VATAmount { get; set; }
        
        [Column(TypeName = "decimal(18,0)")] 
        public decimal TotalAfterVAT { get; set; }
        
        [StringLength(256, MinimumLength = 0)]
        public string Signer { get; set; }
        public DateTime? SignedDate { get; set; }
        [StringLength(512, MinimumLength = 0)]
        public string XmlFilePath { get; set; }
        [StringLength(512, MinimumLength = 0)]
        public string PdfFilePath { get; set; }
        public Guid? ContractId { get; set; }
        public virtual Contract.Contract Contract { get; set; }    
        public virtual ICollection<PaymentRequestInvoice> PaymentRequestInvoices { get; set; }  
        public virtual ICollection<InvoiceDetail> Details { get; set; }  
    }
}
