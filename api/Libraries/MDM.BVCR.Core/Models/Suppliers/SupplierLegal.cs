using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Core.Models.Suppliers
{
    public class SupplierLegal : AuditedEntity
    {
        /// <summary>
        /// Mã pháp lý
        /// </summary>
        [StringLength(15, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Mã số thuế
        /// </summary>
        public string TaxCode { get; set; }

        public virtual ICollection<Supplier> Suppliers { get; set; }
    }
}
