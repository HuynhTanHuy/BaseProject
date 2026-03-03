using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Contract;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Equipments
{
    /// <summary>
    /// Nguồn kinh phí
    /// </summary>
    public class FundingSource : AuditedEntity, IIsUsing
    {
        /// <summary>
        /// Mã BHYT
        /// </summary>
        [Required]
        [StringLength(10, MinimumLength = 0)]
        public string CodeBHYT { get; set; }
        /// <summary>
        /// Mã nguồn kinh phí
        /// </summary>
        [Required]
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên nguồn kinh phí
        /// </summary>
        [Required]
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        public bool IsUsing { get; set; }
        public virtual ICollection<ContractFunding> ContractFundings { get; set; }
    }
}
