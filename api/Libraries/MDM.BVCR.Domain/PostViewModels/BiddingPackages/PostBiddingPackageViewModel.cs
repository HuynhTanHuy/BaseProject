using MDM.BVCR.Domain.PostViewModels.Storages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.PostViewModels.BiddingPackages
{
    public class PostBiddingPackageViewModel
    {
        /// <summary>
        /// Số quyết định
        /// </summary>
        public string DecisionNumber { get; set; }

        /// <summary>
        /// Tên gói thầu
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Tên người chấp nhận
        /// </summary>
        public string Approver { get; set; }

        /// <summary>
        /// Tên dự toán
        /// </summary>
        public string EstimateName { get; set; }

        /// <summary>
        /// Số hợp đồng
        /// </summary>
        public string ContractNumber { get; set; }
        /// <summary>
        /// Ngày quyết định
        /// </summary>
        public DateTime? DecisionDate { get; set; }
        /// <summary>
        /// Ngày hợp đồng
        /// </summary>
        public DateTime? ContractDate { get; set; }
        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
        public List<PostBiddingPackageDetailViewModel> Details { get; set; }
    }
}
