using MDM.BVCR.Core.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Patients
{
    /// <summary>
    /// Đối tượng
    /// </summary>
    public class PatientType : Entity, IIsUsing
    {
        /// <summary>
        /// Mã đối tượng
        /// </summary>
        [Required]
        public string Code { get; set; }

        /// <summary>
        /// Tên đối tượng
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
