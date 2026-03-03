using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostGoodsReceivedNoteTypeViewModel
    {
        [Required]
        [StringLength(5, MinimumLength = 0)]
        public string Code { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }
        public bool IsWithSupplier { get; set; }
        public bool IsUsing { get; set; }
    }
}
