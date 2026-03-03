using MDM.BVCR.Core.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Payment
{
    public class PaymentMethod : AuditedEntity
    {
        /// <summary>
        /// Tên
        /// </summary>
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }
        [StringLength(64, MinimumLength = 0)]
        public string Code { get; set; }
        [StringLength(500)]
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
