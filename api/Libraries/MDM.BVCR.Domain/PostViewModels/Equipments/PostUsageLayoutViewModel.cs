using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostUsageLayoutViewModel
    {
        /// <summary>
        /// Mã hình thức bố trí sử dụng
        /// </summary>
        [Required]
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên hình thức bố trí sử dụng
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
    }
}
