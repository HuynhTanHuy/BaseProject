using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostChecklistViewModel
    {
        /// <summary>
        /// Mã danh mục kiểm tra
        /// </summary>
        [Required]
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên danh mục kiểm tra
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
