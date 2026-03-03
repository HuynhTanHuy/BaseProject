using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Equipments
{
    public class GMDNDecision
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Number { get; set; }

        public string Description { get; set; }

        // Một quyết định có thể liên kết nhiều EquipmentGMDN
        public virtual ICollection<EquipmentGMDN> EquipmentGMDNs { get; set; }

        public GMDNDecision()
        {
            EquipmentGMDNs = new List<EquipmentGMDN>();
        }
    }
}
