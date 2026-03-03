using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.ViewModels.Patients
{
    public class ResultTemplateViewModel : ViewModelEntityId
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
