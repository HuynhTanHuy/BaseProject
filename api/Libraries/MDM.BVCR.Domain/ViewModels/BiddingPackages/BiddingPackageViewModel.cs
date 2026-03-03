using MDM.BVCR.Domain.ViewModels.Storages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.ViewModels.BiddingPackages
{
    public class BiddingPackageViewModel: ViewModelEntityUser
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
        /// Tên dự toán
        /// </summary>
        public string EstimateName {get; set; }

        /// <summary>
        /// Người chấp nhận
        /// </summary>
        public string Approver {  get; set; }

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
        /// Đối tác
        /// </summary>
        public Guid? SupplierId { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
        /// <summary>
        /// Danh mục thầu
        /// </summary>
        public List<BiddingPackageDetailViewModel> Details { get; set; }
        public int CountBiddingPackageItems { get; set; }
    }
}
