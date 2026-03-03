using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Hospitals
{
    public class PostPositionViewModel
    {
        /// <summary>
        /// Mã chức vụ
        /// </summary>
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
