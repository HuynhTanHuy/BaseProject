using MDM.BVCR.Core.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Patients
{
    /// <summary>
    /// Loại dịch vụ
    /// </summary>
    public class ServiceType : Entity, IIsUsing
    {
        /// <summary>
        /// Mã loại dịch vụ
        /// </summary>
        [Required]
        public string Code { get; set; }

        /// <summary>
        /// Tên loại dịch vụ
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
