using MDM.BVCR.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Core.Models.Storages
{
    public class GoodsDeliveryNoteType : AuditedEntity, IIsUsing
    {
        [Required]
        [StringLength(5, MinimumLength = 0)]
        public string Code { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 0)]
        public string Name { get; set; }

        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }
        /// <summary>
        /// = 1 nếu xuất cho đối tác | = 0 nếu xuất cho kkhoa phòng
        /// </summary>
        public bool IsWithSupplier { get; set; }
        public bool IsUsing { get; set; }
    }
}
