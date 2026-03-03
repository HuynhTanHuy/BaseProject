using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDM.BVCR.Domain.PostViewModels.Contracts
{
    public class PostContractViewModel
    {
        /// <summary>
        /// Số hợp đồng
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Loại đối tác
        /// </summary>
        public Guid? PartnerTypeId { get; set; }

        /// <summary>
        /// Tổng giá trị hợp đồng
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Số tiền tạm ứng
        /// </summary>
        public decimal AdvanceAmount { get; set; }

        /// <summary>
        /// Ngày ký hợp đồng
        /// </summary>
        public DateTime? SignedDate { get; set; }

        /// <summary>
        /// Ngày hiệu lực từ
        /// </summary>
        public DateTime? EffectiveFrom { get; set; }

        /// <summary>
        /// Ngày hiệu lực đến
        /// </summary>
        public DateTime? EffectiveTo { get; set; }

        /// <summary>
        /// Trạng thái hợp đồng
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Số ngày thanh toán
        /// </summary>
        public int PaymentTermDays { get; set; }
        /// <summary>
        /// Id Người đại diện (bv)
        /// </summary>
        public Guid? RepId { get; set; }

        /// <summary>
        /// Id phương thức thanh toán
        /// </summary>
        public Guid? PaymentMethodId { get; set; }

        public string PartnerDisplayName { get; set; }
        public Guid? StatusId { get; set; }
        public Guid? TypeId { get; set; }
        public Guid? SupplierBankAccountId { get; set; }
        public List<PostContractDetailViewModel> Details { get; set; }
        public List<PostContractFundingViewModel> Fundings { get; set; }
        public List<PostContractSupplierViewModel> Suppliers { get; set; }
    }
}
