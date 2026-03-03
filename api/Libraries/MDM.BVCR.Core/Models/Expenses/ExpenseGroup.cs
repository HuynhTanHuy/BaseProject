using MDM.BVCR.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Core.Models.Expenses
{
    public class ExpenseGroup:AuditedEntity, IIsUsing
    { /// <summary>
      /// Mã nhóm chi phí
      /// </summary>
        [Required]
        [StringLength(10, MinimumLength = 0)]
        public string Code { get; set; }

        /// <summary>
        /// Tên nhóm chi phí
        /// </summary>
        [Required]
        [StringLength(500, MinimumLength = 0)]
        public string Name { get; set; }
        [Required]
        /// <summary>
        /// Đơn vị tính
        /// </summary>
        [StringLength(50, MinimumLength = 0)]
        public string Unit { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        [StringLength(500, MinimumLength = 0)]
        public string Note { get; set; }

        public bool IsUsing { get; set; }
    }
}
