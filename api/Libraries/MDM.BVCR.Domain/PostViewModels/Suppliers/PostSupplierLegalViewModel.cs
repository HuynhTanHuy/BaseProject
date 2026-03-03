using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Suppliers.SupplierLegals
{
    public class PostSupplierLegalViewModel
    {
        /// <summary>
        /// Mã pháp lý
        /// </summary>
        [Required]
        [StringLength(15, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Mã số thuế
        /// </summary>
        [Required]
        [StringLength(50)]
        public string TaxCode { get; set; }
        public List<PostSupplierViewModel> Suppliers { get; set; } = new();
    }
}
