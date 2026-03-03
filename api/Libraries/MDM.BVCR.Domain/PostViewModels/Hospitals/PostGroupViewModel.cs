using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Hospitals
{
    public class PostGroupViewModel
    {
        /// <summary>
        /// Mã tổ
        /// </summary>
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên tổ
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
