using MDM.BVCR.Core.Models.Identity;
using MDM.BVCR.Core.Models.Payment;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Contract
{
    public class PartnerType : AuditedEntity
    {
        [StringLength(50)]
        public string Code { get; set; }

        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
