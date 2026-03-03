using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Patients
{
    /// <summary>
    /// Nhóm dịch vụ
    /// </summary>
    public class ServiceGroup : Entity, IIsUsing
    {
        /// <summary>
        /// Mã nhóm dịch vụ
        /// </summary>
        [Required]
        public string Code { get; set; }

        /// <summary>
        /// Tên nhóm dịch vụ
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
