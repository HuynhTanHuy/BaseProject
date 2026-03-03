using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments
{
    public class AdvancePaymentRequestViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Ngày lập đề nghị
        /// </summary>
        public DateTime RequestDate { get; set; }

        /// <summary>
        /// Số đề nghị
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Tỷ lệ tạm ứng (%)
        /// </summary>
        public decimal AdvanceRate { get; set; }

        /// <summary>
        /// Số tiền tạm ứng
        /// </summary>
        public decimal AdvanceAmount { get; set; }

        /// <summary>
        /// Hạn thanh toán
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }

        /// <summary>
        /// Ngày ký
        /// </summary>
        public DateTime? SignDate { get; set; }

        /// <summary>
        /// Trạng thái ký
        /// </summary>
        public bool IsSign { get; set; }

        /// <summary>
        /// Id người đề nghị
        /// </summary>
        public Guid RequesterId { get; set; }
        public string RequesterName { get; set; }

        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid? ContractId { get; set; }

        /// <summary>
        /// Số hợp đồng
        /// </summary>
        public string ContractNo { get; set; } 

        /// <summary>
        /// Id tài khoản ngân hàng nhà cung cấp
        /// </summary>
        public Guid SupplierBankAccountId { get; set; }

        public string SupplierBankAccountName { get; set; }

        public string SupplierBankAccountNumber { get; set; }


    }
}
