using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Hospitals
{
    /// <summary>
    /// Chức vụ
    /// </summary>
    public class Position : AuditedEntity
    {
        /// <summary>
        /// Mã chức vụ
        /// </summary>
        [Required]
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên chức vụ
        /// </summary>
        [Required]
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }
    }
}
