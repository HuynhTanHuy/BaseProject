using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Models.Suppliers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Core.Models.BiddingPackages
{
    public class BiddingPackage : AuditedEntityUser
    {
        /// <summary>
        /// Số quyết định
        /// </summary>
        public string DecisionNumber { get; set; }

        /// <summary>
        /// Ngày quyết định
        /// </summary>
        public DateTime? DecisionDate { get; set; }

        /// <summary>
        /// Tên dự toán
        /// </summary>
        public string EstimateName { get; set; }


        /// <summary>s
        /// Tên gói thầu
        /// </summary>s
        public string Name { get; set; }

        /// <summary>
        /// Người phê duyệt
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
        public virtual ICollection<BiddingPackageDetail> Details { get; set; }
        public BiddingPackage()
        {
            Details = [];
        }
    }
}
