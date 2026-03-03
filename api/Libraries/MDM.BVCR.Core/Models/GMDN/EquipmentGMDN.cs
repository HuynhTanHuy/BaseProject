using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MDM.BVCR.Core.Models.Equipments
{
    public class EquipmentGMDN
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        // FK liên kết với GMDNDecision
        public Guid? GMDNDecisionId { get; set; }
        public virtual GMDNDecision GMDNDecision { get; set; }
    }
}
