using System.ComponentModel.DataAnnotations;

namespace MDM.BVCR.Domain.PostViewModels.Equipments
{
    public class PostConsumableMaterialGroupViewModel
    {
        /// <summary>
        /// Mã
        /// </summary>
        [Required]
        [StringLength(3)]
        public string Code { get; set; }

        /// <summary>
        /// Tên
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        public bool IsUsing { get; set; }
        [StringLength(50, MinimumLength = 0)]
        public string Unit { get; set; }
    }
}
