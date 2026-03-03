using MDM.BVCR.Core.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Core.Models.Patients
{
    /// <summary>
    /// Nhóm mẫu kết quả
    /// </summary>
    public class ResultTemplate : Entity, IIsUsing
    {
        /// <summary>
        /// Mã nhóm mẫu kết quả
        /// </summary>
        [Required]
        public string Code { get; set; }

        /// <summary>
        /// Tên nhóm mẫu kết quả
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
