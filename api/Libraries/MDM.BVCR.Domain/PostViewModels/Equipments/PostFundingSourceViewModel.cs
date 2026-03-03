using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostFundingSourceViewModel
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
    }
}
